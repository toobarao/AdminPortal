
document.addEventListener('DOMContentLoaded', function () {

    const table = $('#basic-datatables').DataTable({
        processing: true,      // shows "processing" indicator
        serverSide: true,
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// 🚀 enable server-side paging
        ajax: {
            url: '/Program/GetProgramsPaged', // controller action
            type: 'POST',
            data: function (d) {
                d.statusFilter = $('#status-filter').val(); // 👈 send dropdown value
                d.programTypeFilter = $('#programTypeSelect').val();
                d.channelFilter = $('#channelSelect').val();
                d.weekDayFilter = $('#weekDays').val();
            }
        },
        
        columns: [
            { data: 'id' },
            { data: 'channelName' },
            { data: 'weekDay' },
            { data: 'programTypeName' },
            { data: 'name' },
            { data: 'createdOn' },
            { data: 'modifiedOn' },
            {
                data: 'isActive',
                orderable: false,
                searchable: false,
                render: function (data, type, row) {
                    return `<input type="checkbox" disabled ${data ? "checked" : ""} 
                            class="form-check-input" style="border: 2px solid #6c757d"/>`;
                }
            },
            {
                data: null,
                orderable: false,
                searchable: false,
                render: function (data, type, row) {
                    return `
            <button class="btn btn-sm btn-primary edit-program-btn"
                    data-id="${row.id}"
                    data-name="${row.name}"
                    data-channel="${row.channelId}"
                    data-programtype="${row.programTypeId}"
                    data-weekday="${row.weekDay}"
                    data-active="${row.isActive}">
                    <i class="fas fa-edit"></i>
                Edit
            </button>`;
                }



            }
        ],
      
        pageLength: 25,
        lengthMenu: [10, 25, 50, 100]
    });

    $('#status-filter').on('change', function () {
        table.ajax.reload();
    });
   

    $('#programTypeSelect').select2({
        placeholder: 'Select a program Type',
        allowClear: true
    });

    $('#channelSelect').select2({
        placeholder: 'Select a channel',
        allowClear: true
    });

    // Add Program Modal Trigger
    $(document).on("click", "#addprogrambtn", function () {
      
        const modalElement = document.getElementById('addprogramModal');
        const modal = new bootstrap.Modal(modalElement);
       modalElement.removeAttribute("aria-hidden");
        modal.show();
        // $('#addProgramModal').modal('show');

        $('#ibrandSelect').select2({
            dropdownParent: $('#addProgramModal'),
            placeholder: 'Select a brand',
            width: '100%'
        });

        $('#icommercialSelect').select2({
            dropdownParent: $('#addProgramModal'),
            placeholder: 'Select a commercialId type',
            width: '100%'
        });
    });

    // Add Program Submit
    $('#addprogramForm').on('submit', function (e) {
        e.preventDefault();
        var form = document.getElementById("addprogramForm");
        var formData = new FormData(form);
        formData.delete("isActive");
        formData.append("isActive", $("#addisActive").is(":checked"));
       
      //  console.log($("#addprogramForm").serialize());
        //const formData = {
        //    weekDay: $('select[name="weekday"]').val(),
        //    ChannelId: $('select[name="channelId"]').val(),
        //    ProgramName: $('input[name="programName"]').val(),
        //    IsActive: $('input[name="isActive"]').is(':checked'),
        //    BrandId: $('select[name="brandId"]').val(),
        //    CommercialTypeId: $('select[name="commercialTypeId"]').val()
        //};

        axios.post('/Program/AddProgram', formData)
            .then(response => {
                $('#addProgramModal').modal('hide');
                Swal.fire('Success!', response.data.message || 'Program added successfully.', 'success');
                location.reload();
            })
            .catch(error => handleAxiosError(error));
    });

    // Edit Program Modal Trigger
    //$(document).on("click", ".edit-program-btn", function () {
    //    const id = $(this).data("id");
    //    const name = $(this).data("name");
    //    const isActive = $(this).data("active") === true || $(this).data("active") === "true";

    //    $('#editprogramForm input[name="programName"]').val(name);
    //    $('#editprogramForm input[name="isActive"]').prop('checked', isActive);
    //    $('#editprogramForm').data('program-id', id);

    //    $('#editprogramModal').modal('show');

    //    $('#ebrandSelect').select2({
    //        dropdownParent: $('#editprogramModal'),
    //        placeholder: 'Select a brand',
    //        width: '100%'
    //    });

    //    $('#ecommercialSelect').select2({
    //        dropdownParent: $('#editprogramModal'),
    //        placeholder: 'Select a commercialId type',
    //        width: '100%'
    //    });
    //});

    // Edit Program Submit
    $('#editProgramForm').on('submit', function (e) {
        e.preventDefault();

        const id = $(this).data('program-id');

        //const formData = {
        //    Id: id,
        //    programName: $('input[name="programName"]').val(),
        //    IsActive: $('input[name="isActive"]').is(':checked'),
        //    BrandId: $('select[name="brandId"]').val(),
        //    CommercialTypeId: $('select[name="commercialTypeId"]').val()
        //};
        var form = document.getElementById("editProgramForm");
        var formData = new FormData(form);
        formData.delete("isActive");
        formData.append("isActive", $("#editisActive").is(":checked"));
        

        axios.post('/Program/EditProgram', formData)
            .then(() => {
                $('#editprogramModal').modal('hide');
                Swal.fire('Success!', 'Program updated successfully.', 'success');
                location.reload();
            })
            .catch(error => handleAxiosError(error));
    });

    // Load Programs Button
    $('#loadprogramBtn').click(function () {
        table.ajax.reload();
        
    });

    // Edit Program for Schedule Management
    $(document).on("click", ".edit-program-btn", function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        const channel = $(this).data("channel");
        const programtype = $(this).data("programtype");
       
        const weekdayRaw = $(this).data("weekday");
        console.log(name);
        console.log(weekdayRaw);
        const weekday = weekdayRaw.charAt(0).toUpperCase() + weekdayRaw.slice(1).toLowerCase();
        const isActive = $(this).data("active") === true || $(this).data("active") === "true";

        $('#editProgramForm input[name="Name"]').val(name);
        $('#editProgramForm input[name="Id"]').val(id);
        $('#editProgramForm select[name="ProgramTypeId"]').val(programtype);
        $('#editProgramForm select[name="ChannelId"]').val(channel);
        $('#editProgramForm select[name="WeekDay"]').val(weekday);
        $('#editProgramForm input[name="isActive"]').prop('checked', isActive);

        const modalElement = document.getElementById('editProgramModal');
        const modal = new bootstrap.Modal(modalElement);
        modalElement.removeAttribute("aria-hidden");
        modal.show();
    });

    // Edit Submit for Schedule
   

    function handleAxiosError(error) {
        if (error.response?.status === 400 && error.response.data?.errors) {
            const messages = error.response.data.errors.join('<br>');
            Swal.fire('Validation Error', messages, 'warning');
        } else {
            console.error(error);
            Swal.fire('Error!', 'Something went wrong.', 'error');
        }
    }
});

