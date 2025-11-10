$(document).ready(function () {
    const table = $("#basic-datatables").DataTable({
        serverSide: true,
        processing: true,
        paging: true,
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
        info: true,
        ajax: function (data, callback, settings) {
            const status = $('#status-filter').val();
            const group = $("#status-group").val();
            const payload = { ...data, status,group };
            
            axios.post('/User/GetUsersData', $.param(payload), {
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' }
            })


            //axios.post('/User/GetUsersData', new URLSearchParams(payload))
                .then(response => {
                    callback(response.data);
                })
                .catch(error => {
                    console.error('DataTables error:', error);
                });
        },
        columns: [
            { data: "id" },
            { data: "name" },
            {
                data: 'createdOn',
                render: data => data ? new Date(data).toLocaleDateString('en-CA') : ''
            },
            {
                data: 'modifiedOn',
                render: data => data ? new Date(data).toLocaleDateString('en-CA') : ''
            },
            {
                data: "isActive",
                render: data =>
                    `<div class="form-check">
                        <input class="form-check-input" style="border: 2px solid #6c757d" type="checkbox" disabled ${data ? 'checked' : ''} />
                    </div>`
            },
           
            {
                data: "groupNames",
                render: (data, type, row) => {
                    const groups = (data || '').split(',').map(g => `<li class="dropdown-item">${g}</li>`).join('');
                    return `<div class="btn-group dropdown">
                                <button class="btn btn-secondary dropdown-toggle" data-user-id="${row.id}" type="button" data-bs-toggle="dropdown" >Groups</button>
                                <ul class="dropdown-menu">${groups}</ul>
                            </div>`;
                }
            },
            {
                data: null,
                orderable: false,
                render: (data, type, row) =>
                   
                   
                    `
                  
                    <button class="btn btn-secondary edit-user-btn mx-2"
                             data-id="${row.id}"
                             data-name="${row.name}"
                             data-active="${row.isActive}"
                             data-groups="${row.groupIds}"
                             data-loginid="${row.loginId}">
                               <i class="fa fa-edit"></i>
                        Edit
                    </button>
                    <button  class="btn btn-secondary edit-password-btn mx-2"

                    data-id="${row.id}"
                             data-name="${row.name}"
                             data-active="${row.isActive}"
                             data-groups="${row.groupIds}">
                               <i class="fa fa-edit"></i>
                             
                             Change Password</button>
                    
                    
                    
                    
                    `
                
}
            
        ]
    });

    $('#status-filter').on('change', function () {
        table.ajax.reload();
    });
    $('#status-group').on('change', function () {
        table.ajax.reload();
    });

    $('#add-user-btn').on('click', function () {
        $('#addUserModal').modal('show');
    });

    $('#addUserForm').on('submit', function (e) {
        e.preventDefault();

        //const password = $('#Password').val();
        //const confirmPassword = $('#ConfirmPassword').val();

        //if (password !== confirmPassword) {
        //    Swal.fire({ icon: 'warning', title: 'Mismatch', text: 'Password and Confirm Password do not match.' });
        //    return;
        //}

        //const isActiveChecked = $('input[name="isActive"]:checkbox').is(':checked');
        //const formData = $(this).serializeArray();
        //formData.push({ name: 'isActive', value: isActiveChecked });
        //console.log(formData);
        const password = $('#addPassword').val();
        const confirmPassword = $('#addConfirmPassword').val();
        if (!password) { // empty or only spaces
            Swal.fire({
                icon: 'warning',
                title: 'Missing Password',
                text: 'Please enter a password.'
            });
            return;
        }

        if (!confirmPassword) {
            Swal.fire({
                icon: 'warning',
                title: 'Missing Confirmation',
                text: 'Please confirm your password.'
            });
            return;
        }

        if (password !== confirmPassword) {
            Swal.fire({ icon: 'warning', title: 'Mismatch', text: 'Password and Confirm Password do not match.' });
            return;
        }

        const isActiveChecked = $('#addIsActive').is(':checked');
        let checkedIds = $('.add-group-checkbox:checked').map(function () {
            return $(this).val();
        }).get();

        let formData = $(this).serializeArray().filter(f => f.name !== 'isActive' && f.name !== 'GroupIds');
        console.log()

        // Add isActive
        formData.push({ name: 'isActive', value: isActiveChecked });

        // Add group IDs one by one
        // formData.push({ name: 'GroupIds', value: checkedIds });
        checkedIds.forEach(id => {
            formData.push({ name: 'GroupIds', value: id });
        });
        console.log(formData);
        // Convert to URLSearchParams
        const params = new URLSearchParams();
        let token = $('input[name="__RequestVerificationToken"]').val();
        params.append('__RequestVerificationToken', token);

        formData.forEach(item => {
            params.append(item.name, item.value);
        });


        axios.post('/User/AddUser', params)
            .then(() => {
                Swal.fire({ icon: 'success', title: 'Success', text: 'User inserted successfully!' })
                    .then(() => {
                        $('#addUserModal').modal('hide');
                        location.reload();
                    });
            })
            .catch(error => {
                const errorMsg = error.response?.data?.errors?.join('<br>') || "Something went wrong!";
                Swal.fire({ icon: 'error', title: 'Error', html: errorMsg });
            });
    });

    $(document).on("click", ".edit-user-btn", function () {
        const userId = $(this).data('id');
        const userName = $(this).data('name');
        const isActive = $(this).data('active') === true;
        const groupIds = ($(this).data('groups') || "").toString().split(',');
        setSelectedGroups(groupIds);
        console.log(groupIds);
        const loginid = $(this).data("loginid");
        $("#editLoginId").val(loginid);
        $('#editUserId').val(userId);
        $('#editUserName').val(userName);
        $('#editIsActive').prop('checked', isActive);
        $('#editGroupSelect').val(groupIds).trigger('change');
        $('#editPassword').val('');
        $('#editConfirmPassword').val('');
        $('#editUserModal').modal('show');
    });
    function setSelectedGroups(groupIds) {
        // Uncheck all first
        $('.group-checkbox').prop('checked', false);

        // Check the matching ones
        $('.group-checkbox').each(function () {
            if (groupIds.includes($(this).val())) {
                $(this).prop('checked', true);
            }
        });

        updateGroupDisplay();
    }
    function updateGroupDisplay() {
        let firstCheckedLabel = $('.group-checkbox:checked').first().next('label').text().trim();
        $('#groupDisplay').text(firstCheckedLabel || '');
    }


    //function updateGroupDisplay() {
    //    let checkedLabels = $('.group-checkbox:checked').map(function () {
    //        return $(this).next('label').text().trim();
    //    }).get();

    //    $('#groupDisplay').text(checkedLabels.length > 0 ? checkedLabels.join(', ') : '');
    //}

    // Select all
    $('#selectAllGroups').on('change', function () {
        $('.group-checkbox').prop('checked', $(this).is(':checked'));
        updateGroupDisplay();
    });

    // Update display on checkbox change
    $(document).on('change', '.group-checkbox', function () {
        updateGroupDisplay();

        // Sync select all checkbox
        $('#selectAllGroups').prop(
            'checked',
            $('.group-checkbox:checked').length === $('.group-checkbox').length
        );
    });
    $('#editUserForm').on('submit', function (e) {
        e.preventDefault();

      

        const isActiveChecked = $('input[name="isActive"]:checkbox').is(':checked');
        let checkedIds = $('.group-checkbox:checked').map(function () {
            return $(this).val();
        }).get();

        let formData = $(this).serializeArray().filter(f => f.name !== 'isActive' && f.name !== 'GroupIds');
        console.log()

        // Add isActive
        formData.push({ name: 'isActive', value: isActiveChecked });
       
        // Add group IDs one by one
       // formData.push({ name: 'GroupIds', value: checkedIds });
        checkedIds.forEach(id => {
            formData.push({ name: 'GroupIds', value: id });
        });
        console.log(formData);
        // Convert to URLSearchParams
        const params = new URLSearchParams();
        let token = $('input[name="__RequestVerificationToken"]').val();
        params.append('__RequestVerificationToken', token);

        formData.forEach(item => {
            params.append(item.name, item.value);
        });

        axios.post('/User/EditUser', params)
            .then(() => {
                Swal.fire({ icon: 'success', title: 'Success', text: 'User updated successfully!' })
                    .then(() => {
                        $('#editUserModal').modal('hide');
                        location.reload();
                    });
            })
            .catch(error => {
                const errorMsg = error.response?.data?.errors?.join('<br>') || "Something went wrong!";
                Swal.fire({ icon: 'error', title: 'Error', html: errorMsg });
            });
    });

    const $display = $(".group-display");
    const $checkboxes = $(".group-checkbox");
    const $selectAll = $(".select-all-groups");

    function updateDisplay() {
        let selected = $checkboxes.filter(":checked")
            .map(function () {
                return $(this).siblings("label").text().trim();
            }).get();

        $display.text(selected.length ? selected.join(", ") : "Select Groups");
    }

    // Checkbox change event
    $checkboxes.on("change", updateDisplay);

    // Select All logic
    $selectAll.on("change", function () {
        $checkboxes.prop("checked", $(this).is(":checked"));
        updateDisplay();
    });
    $(document).on("click", ".edit-password-btn",function (e) {
        e.preventDefault();
        console.log("it is clicked");
        $("#userId").val($(this).data("id"));


        $("#editPasswordModal").modal("show");


    });
    $(document).on("click", "#changePassword",function (e) {
        const password = $('#editPassword').val();
        const confirmPassword = $('#editConfirmPassword').val();
        if (!password) { // empty or only spaces
            Swal.fire({
                icon: 'warning',
                title: 'Missing Password',
                text: 'Please enter a password.'
            });
            return;
        }

        if (!confirmPassword) {
            Swal.fire({
                icon: 'warning',
                title: 'Missing Confirmation',
                text: 'Please confirm your password.'
            });
            return;
        }

        if (password !== confirmPassword) {
            Swal.fire({ icon: 'warning', title: 'Mismatch', text: 'Password and Confirm Password do not match.' });
            return;
        }
        var id = $("#userId").val();
        axios.post('/User/EditPassword', {
            userId: id,
            password: password
        })
            .then(() => {
                Swal.fire({ icon: 'success', title: 'Success', text: 'User updated successfully!' })
                    .then(() => {
                        $('#editPasswordModal').modal('hide');
                        location.reload();
                    });
            })
            .catch(error => {
                const errorMsg = error.response?.data?.errors?.join('<br>') || "Something went wrong!";
                Swal.fire({ icon: 'error', title: 'Error', html: errorMsg });
            });

    });

});
