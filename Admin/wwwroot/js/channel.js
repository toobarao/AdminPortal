$(document).ready(function () {
    $("#basic-datatables").DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows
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
    $(document).on("click", ".edit-channel-btn", function () {

        const id = $(this).data("id");
        const name = $(this).data("name");
        const isActive = $(this).data("active") === true || $(this).data("active") === "true";

        Swal.fire({
            title: 'Edit channel',
            html: `
                    <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                            <label for="Id" style="min-width: 100px; margin: 0;">channel Id</label>
                            <input id="Id" class="swal2-input" value="${id}" readonly  style="flex: 1; margin: 0;">
                        </div>
                        <div style="display: flex; align-items: center; gap: 10px;">
                            <label for="nameInput" style="min-width: 100px; margin: 0;">channel Name</label>
                            <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter agency name" style="flex: 1; margin: 0;">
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
                    Swal.showValidationMessage('Please enter a channel name');
                    return false;
                }

                return { id, name: updatedName, isActive: updatedActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { id, name, isActive } = result.value;

                $.ajax({
                    url: '/Channel/Editchannel',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify({ id, name, isActive }),
                    success: function () {
                        Swal.fire('Success!', 'channel updated successfully.', 'success');
                        // Reload or update the UI as needed
                    },
                    error: function () {
                        Swal.fire('Error!', 'Something went wrong.', 'error');
                    }
                });
            }
        });
    });
    $("#add-channel-btn").click(function () {

        // const name = $(this).data("name");
        // const isActive = $(this).data("active") === true || $(this).data("active") === "true";

        Swal.fire({
            title: 'Add channel',
            html: `
                    <div>

                        <div style="display: flex; align-items: center; gap: 10px;">
                            <label for="nameInput" style="min-width: 100px; margin: 0;">channel Name</label>
                            <input id="addName" class="swal2-input"  placeholder="Enter channel name" name="Name" style="flex: 1; margin: 0;">
                        </div>
                        <br/>
                        <div>
                            <input type="checkbox" id="addActive"   name="isActive" style="width: 18px; height: 18px;">
                            <label for="active" style="margin: 0;">Active</label>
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
                    Swal.showValidationMessage('Please enter a channel name');
                    return false;
                }

                return { name: updatedName, isActive: updatedActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { id, name, isActive } = result.value;

                $.ajax({
                    url: '/Channel/Addchannel',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify({ name, isActive }),
                    success: function () {
                        Swal.fire('Success!', 'channel Add successfully.', 'success');
                        // Reload or update the UI as needed
                    },
                    error: function () {
                        Swal.fire('Error!', 'Something went wrong.', 'error');
                    }
                });
            }
        });
    });
});