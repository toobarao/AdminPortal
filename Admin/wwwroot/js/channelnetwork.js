document.addEventListener('DOMContentLoaded', function () {
    // Initialize DataTable
    $('#basic-datatables').DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
});

    // Status filter logic
    document.getElementById('status-filter')?.addEventListener('change', function () {
        const selected = this.value;
        document.querySelectorAll('#basic-datatables tbody tr').forEach(row => {
            const status = row.dataset.status;
            if (selected === 'all' || selected === status) {
                row.style.display = '';
            } else {
                row.style.display = 'none';
            }
        });
    });

    // Edit button click
    document.addEventListener('click', function (e) {
        if (e.target.classList.contains('edit-channelNetwork-btn')) {
            const btn = e.target;
            const id = btn.dataset.id;
            const name = btn.dataset.name;
            const isActive = btn.dataset.active === "true" || btn.dataset.active === true;

            Swal.fire({
                title: 'Edit Channel Network',
                html: `
                    <div>
                        <div style="display: flex; align-items: center; gap: 10px;">
                            <label for="Id" style="min-width: 100px; margin: 0;">Network Id</label>
                            <input id="Id" class="swal2-input" value="${id}" readonly style="flex: 1; margin: 0;">
                        </div>
                        <div style="display: flex; align-items: center; gap: 10px;">
                            <label for="nameInput" style="min-width: 100px; margin: 0;">Network Name</label>
                            <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter channel network name" style="flex: 1; margin: 0;">
                        </div>
                        <br/>
                        <div>
                            <input type="checkbox" id="active" ${isActive ? 'checked' : ''} style="width: 18px; height: 18px;">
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
                        Swal.showValidationMessage('Please enter a channel network name');
                        return false;
                    }

                    return { id, name: updatedName, isActive: updatedActive };
                }
            }).then(result => {
                if (result.isConfirmed) {
                    const { id, name, isActive } = result.value;

                    axios.post('/Channel/EditchannelNetwork', { id, name, isActive })
                        .then(() => {
                            Swal.fire('Success!', 'Channel network updated successfully.', 'success');
                        })
                        .catch(handleAxiosError);
                }
            });
        }
    });

    // Add new network button
    document.getElementById('add-channelNetwork-btn')?.addEventListener('click', function () {
        Swal.fire({
            title: 'Add Channel Network',
            html: `
                <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label for="nameInput" style="min-width: 100px; margin: 0;">Network Name</label>
                        <input id="addName" class="swal2-input" placeholder="Enter channel network name" name="Name" style="flex: 1; margin: 0;">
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
                const updatedName = document.getElementById('addName').value.trim();
                const updatedActive = document.getElementById('addActive').checked;

                if (!updatedName) {
                    Swal.showValidationMessage('Please enter a channel network name');
                    return false;
                }

                return { name: updatedName, isActive: updatedActive };
            }
        }).then(result => {
            if (result.isConfirmed) {
                const { name, isActive } = result.value;

                axios.post('/Channel/AddchannelNetwork', { name, isActive })
                    .then(() => {
                        Swal.fire('Success!', 'Channel network added successfully.', 'success');
                    })
                    .catch(handleAxiosError);
            }
        });
    });

    // Reusable Axios error handler
    function handleAxiosError(error) {
        const xhr = error.response;
        if (xhr?.status === 400 && xhr.data?.errors) {
            const errors = xhr.data.errors;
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
