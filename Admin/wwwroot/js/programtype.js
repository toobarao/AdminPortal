// programTypeManager.js

document.addEventListener("DOMContentLoaded", function () {
    // Initialize DataTable
    $('#basic-datatables').DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows
        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
});

    // Filter rows by status
    $('#status-filter').on('change', function () {
        const selected = $(this).val();

        $('#basic-datatables tbody tr').each(function () {
            const status = $(this).data('status');

            if (selected === 'all' || selected === status) {
                $(this).show();
            } else {
                $(this).hide();
            }
        });
    });

    // Edit Program Type
    $(document).on("click", ".edit-programType-btn", function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        const isActive = $(this).data("active") === true || $(this).data("active") === "true";

        Swal.fire({
            title: 'Edit Program Type',
            html: `
                <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label for="Id" style="min-width: 100px; margin: 0;">Program Type Id</label>
                        <input id="Id" class="swal2-input" value="${id}" readonly style="flex: 1; margin: 0;">
                    </div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label for="nameInput" style="min-width: 100px; margin: 0;">Program Type Name</label>
                        <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter program type name" style="flex: 1; margin: 0;">
                    </div>
                    <br/>
                    <div>
                        <input type="checkbox" id="active" ${isActive ? "checked" : ""} style="width: 18px; height: 18px;">
                        <label for="active" style="margin: 0;">Active</label>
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
                    Swal.showValidationMessage('Please enter a program type name');
                    return false;
                }

                return { id, name: updatedName, isActive: updatedActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { id, name, isActive } = result.value;

                axios.post('/Program/EditprogramType', { id, name, isActive })
                    .then(() => {
                        Swal.fire('Success!', 'Program type updated successfully.', 'success');
                    })
                    .catch((error) => handleAxiosError(error));
            }
        });
    });

    // Add Program Type
    $("#add-programType-btn").click(function () {
        Swal.fire({
            title: 'Add Program Type',
            html: `
                <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label for="nameInput" style="min-width: 100px; margin: 0;">Program Type Name</label>
                        <input id="addName" class="swal2-input" placeholder="Enter program type name" name="Name" style="flex: 1; margin: 0;">
                    </div>
                    <br/>
                    <div>
                        <input type="checkbox" id="addActive" name="isActive" style="width: 18px; height: 18px;">
                        <label for="addActive" style="margin: 0;">Active</label>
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
                    Swal.showValidationMessage('Please enter a program type name');
                    return false;
                }

                return { name, isActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { name, isActive } = result.value;

                axios.post('/Program/AddprogramType', { name, isActive })
                    .then(() => {
                        Swal.fire('Success!', 'Program type added successfully.', 'success');
                    })
                    .catch((error) => handleAxiosError(error));
            }
        });
    });
});

// Centralized error handler
function handleAxiosError(error) {
    if (error.response && error.response.status === 400 && error.response.data.errors) {
        const errors = error.response.data.errors;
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
}
