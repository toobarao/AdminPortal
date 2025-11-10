document.addEventListener("DOMContentLoaded", function () {
    const table = $("#basic-datatables").DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
});

    // Status Filter Handler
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

    // Edit Group
    $(document).on("click", ".edit-group-btn", function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        const isActive = $(this).data("active") === true || $(this).data("active") === "true";

        Swal.fire({
            title: 'Edit Group',
            html: `
                <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label style="min-width: 100px;">Group ID</label>
                        <input readonly class="swal2-input" value="${id}" style="flex: 1;">
                    </div><br/>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label style="min-width: 100px;">Group Name</label>
                        <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter group name" style="flex: 1;">
                    </div><br/>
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
                    Swal.showValidationMessage('Please enter a group name');
                    return false;
                }

                return { id, name: updatedName, isActive: updatedActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { id, name, isActive } = result.value;

                axios.post('/User/EditGroup', { id, name, isActive })
                    .then(res => {
                        Swal.fire('Success!', res.data.message, 'success').then(() => {
                            location.reload();
                        });
                    })
                    .catch(error => {
                        Swal.fire('Error!', error.response?.data?.message || 'Something went wrong.', 'error');
                    });
            }
        });
    });

    // Add Group
    $("#add-group-btn").on("click", function () {
        Swal.fire({
            title: 'Add Group',
            html: `
                <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label style="min-width: 100px;">Group Name</label>
                        <input id="addName" class="swal2-input" placeholder="Enter group name" name="Name" style="flex: 1;">
                    </div><br/>
                    <div>
                        <input type="checkbox" id="addActive" name="isActive" style="width: 18px; height: 18px;">
                        <label for="addActive">Active</label>
                    </div>
                </div>
            `,
            showCancelButton: true,
            confirmButtonText: 'Insert',
            cancelButtonText: 'Cancel',
            preConfirm: () => {
                const updatedName = document.getElementById('addName').value.trim();
                const updatedActive = document.getElementById('addActive').checked;

                if (!updatedName) {
                    Swal.showValidationMessage('Please enter a group name');
                    return false;
                }

                return { name: updatedName, isActive: updatedActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { name, isActive } = result.value;

                axios.post('/User/AddGroup', { name, isActive })
                    .then(res => {
                        Swal.fire('Success!', res.data.message, 'success').then(() => {
                            location.reload();
                        });
                    })
                    .catch(error => {
                        Swal.fire('Error!', error.response?.data?.message || 'Something went wrong.', 'error');
                    });
            }
        });
    });
});
