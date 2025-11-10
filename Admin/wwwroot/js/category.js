document.addEventListener('DOMContentLoaded', function () {
    const table = $('#basic-datatables').DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows
      
        pageLength: 25,
       
        lengthMenu: [10, 25, 50, 100], responsive: true 
    });

    // Status Filter
    //document.getElementById('status-filter').addEventListener('change', function () {
    //    const selected = this.value;
    //    document.querySelectorAll('#basic-datatables tbody tr').forEach(row => {
    //        const status = row.getAttribute('data-status');
    //        if (selected === 'all' || selected === status) {
    //            row.style.display = '';
    //        } else {
    //            row.style.display = 'none';
    //        }
    //    });
    //});
    // Custom filter for status column
    $.fn.dataTable.ext.search.push(function (settings, data, dataIndex, rowData, counter) {
        const selectedStatus = document.getElementById('status-filter').value;
        const row = settings.aoData[dataIndex].nTr; // Get the actual <tr> element
        const status = row.getAttribute('data-status');

        if (selectedStatus === 'all' || selectedStatus === status) {
            return true;
        }
        return false;
    });

    document.getElementById('status-filter').addEventListener('change', function () {
        table.draw(); // Redraw the DataTable with the new filter
    });

    // Edit Category
    document.addEventListener('click', function (e) {
        if (e.target.classList.contains('edit-category-btn')) {
            const button = e.target;
            const id = button.getAttribute('data-id');
            const name = button.getAttribute('data-name');
            const isActive = button.getAttribute('data-active') === 'true';

            Swal.fire({
                title: 'Edit Category',
                html: `
                    <div>
                        <div style="display: flex; align-items: center; gap: 10px;">
                            <label for="Id" style="min-width: 100px; margin: 0;">Category Id</label>
                            <input id="Id" class="swal2-input" value="${id}" readonly style="flex: 1; margin: 0;">
                        </div>
                        <div style="display: flex; align-items: center; gap: 10px;">
                            <label for="nameInput" style="min-width: 100px; margin: 0;">Category Name</label>
                            <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter category name" style="flex: 1; margin: 0;">
                        </div>
                        <br/>
                        <div>
                            <input type="checkbox" id="active" ${isActive ? 'checked' : ''} style="width: 18px; height: 18px;">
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
                        Swal.showValidationMessage('Please enter a category name');
                        return false;
                    }

                    return { id, name: updatedName, isActive: updatedActive };
                }
            }).then((result) => {
                if (result.isConfirmed) {
                    const { id, name, isActive } = result.value;

                    axios.post('/Brand/EditCategory', { id, name, isActive })
                        .then(res => {
                            Swal.fire('Success!', res.data.message, 'success').then(() => location.reload());
                        })
                        .catch(err => {
                            if (err.response && err.response.status === 400 && err.response.data.errors) {
                                const errors = err.response.data.errors;
                                let errorMessages = '';
                                for (const key in errors) {
                                    errorMessages += errors[key].join('<br>') + '<br>';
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

    // Add Category
    const addBtn = document.getElementById('add-category-btn');
    if (addBtn) {
        addBtn.addEventListener('click', function () {
            Swal.fire({
                title: 'Add Category',
                html: `
                    <div>
                        <div style="display: flex; align-items: center; gap: 10px;">
                            <label for="addName" style="min-width: 100px;">Category Name</label>
                            <input id="addName" class="swal2-input" placeholder="Enter category name" style="flex: 1;">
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
                        Swal.showValidationMessage('Please enter a category name');
                        return false;
                    }

                    return { name, isActive };
                }
            }).then((result) => {
                if (result.isConfirmed) {
                    const { name, isActive } = result.value;

                    axios.post('/Brand/AddCategory', { name, isActive })
                        .then(res => {
                            Swal.fire('Success!', res.data.message, 'success').then(() => location.reload());
                        })
                        .catch(err => {
                            if (err.response && err.response.status === 400 && err.response.data.errors) {
                                const errors = err.response.data.errors;
                                let errorMessages = '';
                                for (const key in errors) {
                                    errorMessages += errors[key].join('<br>') + '<br>';
                                }
                                Swal.fire('Validation Error', errorMessages, 'error');
                            } else {
                                Swal.fire('Error!', 'Something went wrong.', 'error');
                            }
                        });
                }
            });
        });
    }
});
