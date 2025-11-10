// subcategory.js

document.addEventListener('DOMContentLoaded', function () {
 

 
    document.getElementById('status-filter')?.addEventListener('change', function () {
        const selected = this.value;
        document.querySelectorAll('#basic-datatables tbody tr').forEach(row => {
            const status = row.getAttribute('data-status');
            row.style.display = (selected === 'all' || selected === status) ? '' : 'none';
        });
    });

   
    // Add Subcategory Modal
    document.getElementById('add-subcategory-btn')?.addEventListener('click', function () {
        $('#addSubcategoryModal').modal('show');
    });

    // Submit Add Form
    document.getElementById('addSubcategoryForm')?.addEventListener('submit', async function (e) {
        e.preventDefault();

        const formData = {
            Name: this.querySelector('input[name="subcategoryName"]').value,
            IsActive: this.querySelector('input[name="isActive"]').checked,
            CategoryId: this.querySelector('select[name="categoryId"]').value,
        };

        try {
            await axios.post('/Brand/AddSubcategory', formData);
            $('#addSubcategoryModal').modal('hide');
            Swal.fire('Success!', 'Subcategory added successfully.', 'success');
            location.reload();
        } catch (error) {
            handleAxiosError(error);
        }
    });

    // Edit Subcategory Button Handler
    $(document).on('click', '.edit-subcategory-btn', function () {
        const id = $(this).data('id');
        const name = $(this).data('name');
        const isActive = $(this).data('active') === true || $(this).data('active') === 'true';
        const selectedCategoryId = $(this).data('category-id');
        const allCategories = window.allCategories || []; // Provide this globally via Razor if needed

        const categoryOptions = allCategories.map(cat => {
            const selected = cat.id == selectedCategoryId ? 'selected' : '';
            return `<option value="${cat.id}" ${selected}>${cat.name}</option>`;
        }).join('');

        Swal.fire({
            title: 'Edit Subcategory',
            html: `
                <div>
                    <div style="display: flex; flex-direction: row; gap: 3px;">
                        <label style="min-width: 134px;" class="mt-4">Subcategory Name</label>
                        <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter subcategory name">
                    </div>
                    <br/>
                    <div style="display: flex; flex-direction: row; gap: 10px;">
                        <label style="min-width: 100px;" class="mt-2">Select Category</label>
                        <select id="categoryDropdown" class="form-select swal2-input">
                            ${categoryOptions}
                        </select>
                    </div>
                    <br/>
                    <div style="margin-top: 10px;">
                        <input type="checkbox" id="active" ${isActive ? 'checked' : ''}>
                        <label for="active">Active</label>
                    </div>
                </div>
            `,
            showCancelButton: true,
            confirmButtonText: 'Update',
            preConfirm: () => {
                const updatedName = document.getElementById('nameInput').value.trim();
                const updatedActive = document.getElementById('active').checked;
                const updatedCategoryId = document.getElementById('categoryDropdown').value;

                if (!updatedName) {
                    Swal.showValidationMessage('Please enter a subcategory name');
                    return false;
                }

                return { id, name: updatedName, isActive: updatedActive, categoryId: updatedCategoryId };
            }
        }).then(async (result) => {
            if (result.isConfirmed) {
                try {
                    await axios.post('/Brand/EditSubcategory', result.value);
                    Swal.fire('Success!', 'Subcategory updated successfully.', 'success');
                    location.reload();
                } catch (error) {
                    handleAxiosError(error);
                }
            }
        });
    });
    const dataTable = $('#basic-datatables').DataTable({
               
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows
        ordering: false,
        pageLength: 25,
      
        lengthMenu: [10, 25, 50, 100],
}); // Use the already initialized instance

    document.getElementById('selectCategory')?.addEventListener('change', async function () {
        const categoryId = this.value;
        if (!categoryId) return;

        try {
            const response = await axios.get('/Brand/GetSubcategoriesByCategoryId', {
                params: { categoryId }
            });

            const data = response.data;

            // Clear all rows from DataTable (including DataTables' internal memory)
            dataTable.clear();

            if (data && data.length > 0) {
                data.forEach(sub => {
                    const created = new Date(sub.createdOn).toISOString().split('T')[0];
                    let modified = '';
                    if (sub.modifiedOn) {
                        // Only format modifiedOn if it exists
                        modified = new Date(sub.modifiedOn).toISOString().split('T')[0];
                    }
                  //  const modified = new Date(sub.modifiedOn).toISOString().split('T')[0];
                    const isActive = +sub.isActive === 1;
                    const status = isActive ? 'active' : 'inactive';

                    // Add the row and get a reference to it
                    const row = dataTable.row.add([
                        sub.id,
                        sub.name,
                        sub.categoryName,
                        created,
                        modified,
                        `<div class="form-check">
            <input class="form-check-input" type="checkbox" disabled
                ${isActive ? 'checked' : ''}
                style="border: 2px solid #6c757d" />
        </div>`,
                        `<button class="btn btn-secondary edit-subcategory-btn"
            data-id="${sub.id}"
            data-name="${sub.name}"
            data-category-id="${sub.categoryId}"
            data-active="${sub.isActive}">
             <i class="fas fa-edit"></i>
            Edit
        </button>`
                    ]);

                    // Set the data-status attribute on the actual <tr>
                    $(row.node()).attr('data-status', status);
                });

              
            } else {
                dataTable.row.add([
                    '-', 'No subcategories found.', '-', '-', '-', '-', '-'
                ]);
            }

            dataTable.draw(); // Refresh DataTable with new data
        } catch (error) {
            alert('Failed to load subcategories.');
        }
    });

    
   
});

// Utility function to show Axios validation/server errors
function handleAxiosError(error) {
    if (error.response?.status === 400 && error.response.data?.errors) {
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
