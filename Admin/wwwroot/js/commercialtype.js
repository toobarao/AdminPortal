document.addEventListener('DOMContentLoaded', function () {
    $('#basic-datatables').DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
});

    document.getElementById('status-filter')?.addEventListener('change', function () {
        const selected = this.value;

        document.querySelectorAll('#basic-datatables tbody tr').forEach(function (row) {
            const status = row.dataset.status;
            row.style.display = (selected === 'all' || selected === status) ? '' : 'none';
        });
    });

    document.addEventListener('click', function (event) {
        if (event.target.closest('.edit-commercialtype-btn')) {
            const btn = event.target.closest('.edit-commercialtype-btn');
            const id = btn.dataset.id;
            const name = btn.dataset.name;
            const isActive = btn.dataset.active === 'true';
            const isLA = btn.dataset.la === 'true';

            Swal.fire({
                title: 'Edit CommercialType',
                html: `
                    <div>
                        <div style="display: flex; align-items: center; gap: 7px;">
                            <label for="nameInput" style="min-width: 100px; margin: 0;">Commercial Type ID</label>
                            <input class="swal2-input" value="${id}" readonly style="flex: 1; margin: 0;">
                        </div>
                        <br/>
                        <div style="display: flex; align-items: center; gap: 7px;">
                            <label for="nameInput" style="min-width: 100px; margin: 0;">Commercial Type Name</label>
                            <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter agency name" style="flex: 1; margin: 0;">
                        </div>
                        <br/>
                        <div>
                            <input type="checkbox" id="la" ${isLA ? 'checked' : ''} style="width: 18px; height: 18px;">
                            <label for="la" style="margin: 0;">LA</label>
                        </div>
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
                    const updatedLA = document.getElementById('la').checked;

                    if (!updatedName) {
                        Swal.showValidationMessage('Please enter a commercial type name');
                        return false;
                    }

                    return { id, name: updatedName, isActive: updatedActive, isLA: updatedLA };
                }
            }).then((result) => {
                if (result.isConfirmed) {
                    const { id, name, isActive, isLA } = result.value;

                    axios.post('/Brand/EditCommercialType', {
                        id,
                        name,
                        isActive,
                        isLA
                    })
                        .then(res => {
                            Swal.fire('Success!', res.data.message, 'success').then(() => {
                                location.reload();
                            });
                        })
                        .catch(err => {
                            if (err.response && err.response.status === 400 && err.response.data.errors) {
                                const errors = err.response.data.errors;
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
        }
    });

    document.getElementById('add-commercialtype-btn')?.addEventListener('click', function () {
        Swal.fire({
            title: 'Add Commercial Type',
            html: `
                <div>
                    <div style="display: flex; align-items: center;">
                        <label for="addName" style="min-width: 100px; margin: 0;">Commercial Type Name</label>
                        <input id="addName" class="swal2-input" placeholder="Enter commercial type name" style="flex: 1; margin: 0;">
                    </div>
                    <br/>
                    <div class="d-flex flex-wrap gap-3 justify-content-center">
                        <div>
                            <input type="checkbox" id="addLA" style="width: 18px; height: 18px;">
                            <label for="addLA" style="margin: 0;">LA</label>
                        </div>
                        <div>
                            <input type="checkbox" id="addActive" style="width: 18px; height: 18px;">
                            <label for="addActive" style="margin: 0;">Active</label>
                        </div>
                    </div>
                </div>
            `,
            showCancelButton: true,
            confirmButtonText: 'Insert',
            cancelButtonText: 'Cancel',
            preConfirm: () => {
                const name = document.getElementById('addName').value.trim();
                const isLA = document.getElementById('addLA').checked;
                const isActive = document.getElementById('addActive').checked;

                if (!name) {
                    Swal.showValidationMessage('Please enter a commercial type name');
                    return false;
                }

                return { name, isActive, isLA };
            }
        }).then(result => {
            if (result.isConfirmed) {
                const { name, isActive, isLA } = result.value;

                axios.post('/Brand/AddCommercialType', {
                    name,
                    isActive,
                    isLA
                })
                    .then(res => {
                        Swal.fire('Success!', res.data.message, 'success').then(() => {
                            location.reload();
                        });
                    })
                    .catch(err => {
                        if (err.response && err.response.status === 400 && err.response.data.errors) {
                            const errors = err.response.data.errors;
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
