$(document).ready(function () {
    $("#basic-datatables").DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
    });

    $('#status-filter').on('change', function () {
        var selected = $(this).val();
        $('#basic-datatables tbody tr').each(function () {
            var status = $(this).data('status');
            if (selected === 'all' || selected === status) {
                $(this).show();
            } else {
                $(this).hide();
            }
        });
    });

    $(document).on("click", ".edit-workstationType-btn", function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        const isActive = $(this).data("active") === true || $(this).data("active") === "true";

        Swal.fire({
            title: 'Edit Workstation Type',
            html: `
                <div>
                    <div style="display: flex; align-items: center; ">
                        <label for="Id" style="min-width: 130px;">Workstation Type Id</label>
                        <input id="Id" class="swal2-input" value="${id}" readonly>
                    </div>
                    <div style="display: flex; align-items: center;">
                        <label for="nameInput" style="min-width: 149px;">Workstation Type Name</label>
                        <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter workstation type name">
                    </div>
                    <br/>
                    <div>
                        <input type="checkbox" id="active" ${isActive ? "checked" : ""} style="width: 18px; height: 18px;">
                        <label for="active">Active</label>
                    </div>
                </div>
            `,
            showCancelButton: true,
            confirmButtonText: 'Update',
            cancelButtonText: 'Cancel',
            preConfirm: () => {
                const updatedName = document.getElementById('nameInput').value.trim();
                const updatedActive = document.getElementById('active').checked;

                if (!updatedName) {
                    Swal.showValidationMessage('Please enter a WorkstationType name');
                    return false;
                }

                return { id, name: updatedName, isActive: updatedActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { id, name, isActive } = result.value;

                axios.post('/WorkStation/EditworkstationType', {
                    id, name, isActive
                }, {
                    headers: { 'Content-Type': 'application/json' }
                })
                    .then(() => {
                        Swal.fire('Success!', 'Workstation Type updated successfully.', 'success');
                    })
                    .catch(error => {
                        const xhr = error.response;
                        if (xhr && xhr.status === 400 && xhr.data.errors) {
                            const errors = xhr.data.errors;
                            let errorMessages = '';
                            for (const key in errors) {
                                if (errors.hasOwnProperty(key)) {
                                    errorMessages += errors[key].join('<br>') + '<br>';
                                }
                            }
                            Swal.fire('Validation Error', errorMessages, 'error');
                        } else {
                            Swal.fire('Error!', 'Something went wrong.', 'error');
                        }
                    });
            }
        });
    });

    $("#add-workstationType-btn").click(function () {
        Swal.fire({
            title: 'Add Workstation Type',
            html: `
                <div>
                    <div style="display: flex; align-items: center;">
                        <label for="nameInput" style="min-width: 100px;"> Type Name</label>
                        <input id="addName" class="swal2-input" placeholder="Enter workstation type name">
                    </div>
                    <br/>
                    <div>
                        <input type="checkbox" id="addActive" style="width: 18px; height: 18px;">
                        <label for="addActive">Active</label>
                    </div>
                </div>
            `,
            showCancelButton: true,
            confirmButtonText: 'Insert',
            cancelButtonText: 'Cancel',
            preConfirm: () => {
                const name = document.getElementById('addName').value.trim();
                const isActive = document.getElementById('addActive').checked;

                if (!name) {
                    Swal.showValidationMessage('Please enter a Workstation Type name');
                    return false;
                }

                return { name, isActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { name, isActive } = result.value;

                axios.post('/WorkStation/AddworkstationType', {
                    name, isActive
                }, {
                    headers: { 'Content-Type': 'application/json' }
                })
                    .then(() => {
                        Swal.fire('Success!', 'Workstation Type added successfully.', 'success');
                    })
                    .catch(error => {
                        const xhr = error.response;
                        if (xhr && xhr.status === 400 && xhr.data.errors) {
                            const errors = xhr.data.errors;
                            let errorMessages = '';
                            for (const key in errors) {
                                if (errors.hasOwnProperty(key)) {
                                    errorMessages += errors[key].join('<br>') + '<br>';
                                }
                            }
                            Swal.fire('Validation Error', errorMessages, 'error');
                        } else {
                            Swal.fire('Error!', 'Something went wrong.', 'error');
                        }
                    });
            }
        });
    });
});
