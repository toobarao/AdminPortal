// channelFamilyManager.js

$(document).ready(function () {
    const table = $("#basic-datatables").DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
});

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

    $(document).on("click", ".edit-channelFamily-btn", function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        const isActive = $(this).data("active") === true || $(this).data("active") === "true";

        Swal.fire({
            title: 'Edit Channel Family',
            html: `
                <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label for="Id" style="min-width: 100px; margin: 0;">Channel Family Id</label>
                        <input id="Id" class="swal2-input" value="${id}" readonly style="flex: 1; margin: 0;">
                    </div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label for="nameInput" style="min-width: 100px; margin: 0;">Channel Family Name</label>
                        <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter channel name" style="flex: 1; margin: 0;">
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
                    Swal.showValidationMessage('Please enter a channel family name');
                    return false;
                }

                return { id, name: updatedName, isActive: updatedActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { id, name, isActive } = result.value;

                axios.post('/Channel/EditchannelFamily', { id, name, isActive })
                    .then(() => {
                        Swal.fire('Success!', 'Channel family updated successfully.', 'success');
                        // Optional: reload table or data
                    })
                    .catch(handleError);
            }
        });
    });

    $("#add-channelFamily-btn").click(function () {
        Swal.fire({
            title: 'Add Channel Family',
            html: `
                <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label for="nameInput" style="min-width: 100px; margin: 0;">Channel Family Name</label>
                        <input id="addName" class="swal2-input" placeholder="Enter channel family name" name="Name" style="flex: 1; margin: 0;">
                    </div>
                    <br/>
                    <div>
                        <input type="checkbox" id="addActive" name="isActive" style="width: 18px; height: 18px;">
                        <label for="active" style="margin: 0;">Active</label>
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
                    Swal.showValidationMessage('Please enter a channel family name');
                    return false;
                }

                return { name, isActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { name, isActive } = result.value;

                axios.post('/Channel/AddchannelFamily', { name, isActive })
                    .then(() => {
                        Swal.fire('Success!', 'Channel family added successfully.', 'success');
                        // Optional: reload table or data
                    })
                    .catch(handleError);
            }
        });
    });

    function handleError(error) {
        if (error.response && error.response.status === 400 && error.response.data?.errors) {
            const errors = error.response.data.errors;
            let errorMessages = '';
            for (const key in errors) {
                if (Object.hasOwn(errors, key)) {
                    errorMessages += errors[key].join('<br>') + '<br>';
                }
            }
            Swal.fire('Validation Error', errorMessages, 'error');
        } else {
            Swal.fire('Error!', 'Something went wrong.', 'error');
        }
    }
});
