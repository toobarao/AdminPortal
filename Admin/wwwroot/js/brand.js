// brand-management.js

$(document).ready(function () {
    const table = $("#basic-datatables").DataTable({
        processing: true,
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows
        serverSide: true,
        paging: true,
        pageLength: 25, 
        lengthMenu: [10, 25, 50, 100],
        info: true,
        ajax: function (data, callback) {
            const statusVal = $('#status-filter').val();
            data.status = statusVal === 'active' ? '1' : (statusVal === 'inactive' ? '0' : 'all');
            const subcategoryId = $('#subcategorySelect').val();
            if (subcategoryId) data.subcategoryId = subcategoryId;

            const formData = new URLSearchParams();
            Object.keys(data).forEach(key => {
                if (typeof data[key] === 'object' && data[key] !== null) {
                    // Handle nested objects (like search[value])
                    Object.keys(data[key]).forEach(subKey => {
                        formData.append(`${key}[${subKey}]`, data[key][subKey]);
                    });
                } else {
                    formData.append(key, data[key]);
                }
            });


            axios.post('/Brand/GetPagedBrands', formData, {
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded'
                }
            })
                .then(res => callback(res.data))
                .catch(err => {
                    console.error(err);
                    callback({ data: [], recordsTotal: 0, recordsFiltered: 0 });
                });
        }
,
        columns: [
            { data: 'id' },
            { data: 'name' },
            { data: 'subcategoryName' },
            { data: 'categoryName' },
            {
                data: 'createdOn',
                render: function (data) {
                    if (!data) return '';
                    return new Date(data).toLocaleDateString('en-CA');
                }
            },
            {
                data: 'modifiedOn',
                render: function (data) {
                    if (!data) return '';
                    return new Date(data).toLocaleDateString('en-CA');
                }
            },
            {
                data: 'isActive',
                render: function (data) {
                    return `<input type="checkbox" class="form-check-input" disabled ${data ? 'checked' : ''}>`;
                }
            },
            {
                data: null,
                render: function (data) {
                    return `
                        <button class="btn btn-secondary edit-brand-btn"
                            data-id="${data.id}"
                            data-name="${data.name}"
                            data-active="${data.isActive}"
                            data-subcategoryid="${data.subcategoryId}"
                            data-agencyid="${data.agencyId}"
                            data-companyid="${data.companyId}"
                            data-categoryid="${data.categoryId}">
                              <i class="fas fa-edit"></i>
                            Edit
                        </button>
                    `;
                }
            }
        ]
    });

    $('#subcategorySelect, #status-filter').on('change', function () {
        table.ajax.reload();
    });

    $('#categorySelect, #subcategorySelect, #icategorySelect, #isubcategorySelect').select2({
        placeholder: 'Select',
        allowClear: true
    });

    $('#categorySelect').on('change', function () {
        loadSubcategories($(this).val(), '#subcategorySelect');
    });

    $('#icategorySelect').on('change', function () {
        loadSubcategories($(this).val(), '#isubcategorySelect');
    });

    function loadSubcategories(categoryId, targetSelector, selectedId = null) {
        if (!categoryId) {
            $(targetSelector).empty().append('<option value="">-- Select Subcategory --</option>');
            return;
        }

        axios.get('/Brand/GetSubcategoriesByCategoryId', {
            params: { categoryId: categoryId }
        })
            .then(function (response) {
                const data = response.data;
                const dropdown = $(targetSelector);
                dropdown.empty().append('<option value="">-- Select Subcategory --</option>');

                data.forEach(function (sub) {
                    const selected = selectedId == sub.id ? 'selected' : '';
                    dropdown.append(`<option value="${sub.id}" ${selected}>${sub.name}</option>`);
                });

                dropdown.trigger('change');
            })
            .catch(function () {
                alert('Failed to load subcategories.');
            });
    }

    // Add Modal
    $(document).on("click", "#add-brand-btn", function () {
        $('#addBrandModal').modal('show');
        ['#icategorySelect', '#isubcategorySelect', '#companySelect', '#agencySelect'].forEach(function (sel) {
            $(sel).select2({
                dropdownParent: $('#addBrandModal'),
                placeholder: 'Select',
                width: '100%'
            });
        });
    });

    $('#addBrandForm').on('submit', function (e) {
        e.preventDefault();

        const formData = {
            BrandName: $('input[name="brandName"]', this).val(),
            IsActive: $('input[name="isActive"]', this).is(':checked'),
            CategoryId: $('select[name="categoryId"]', this).val(),
            SubcategoryId: $('select[name="subcategoryId"]', this).val(),
            CompanyId: $('#companyToggle').is(':checked') ? $('#companySelect').val() : null,
            AgencyId: $('#agencyToggle').is(':checked') ? $('#agencySelect').val() : null
        };

        axios.post('/Brand/AddBrand', formData)
            .then(function (response) {
                $('#addBrandModal').modal('hide');
                Swal.fire('Success!', response.data.message, 'success').then(() => location.reload());
            })
            .catch(function (error) {
                Swal.fire('Error!', error.response?.data?.message || 'Something went wrong.', 'error');
            });
    });

    // Edit Modal
    $(document).on("click", ".edit-brand-btn", function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        const subcategoryId = $(this).data("subcategoryid");
        const agencyId = $(this).data("agencyid");
        const companyId = $(this).data("companyid");
        const categoryId = $(this).data("categoryid");
        const isActive = $(this).data("active") === true || $(this).data("active") === "true";

        $('#editBrandModal').modal('show');

        $('#ecategorySelect, #esubcategorySelect, #ecompanySelect, #eagencySelect').select2({
            dropdownParent: $('#editBrandModal'),
            width: '100%'
        });

        $('#editBrandForm input[name="Id"]').val(id);
        $('#editBrandForm input[name="brandName"]').val(name);
        $('#editBrandForm input[name="isActive"]').prop('checked', isActive);
        $('#ecompanySelect').val(companyId).trigger('change');
        $('#eagencySelect').val(agencyId).trigger('change');
        $('#ecategorySelect').val(categoryId).trigger('change');

        loadSubcategories(categoryId, '#esubcategorySelect', subcategoryId);
    });

    $('#editBrandForm #ecategorySelect').on('change', function () {
        const newCategoryId = $(this).val();
        loadSubcategories(newCategoryId, '#esubcategorySelect');
    });

    $('#editBrandForm').on('submit', function (e) {
        e.preventDefault();

        const formData = {
            BrandId: $('input[name="Id"]', this).val(),
            BrandName: $('input[name="brandName"]', this).val(),
            IsActive: $('input[name="isActive"]', this).is(':checked'),
            CategoryId: $('select[name="categoryId"]', this).val(),
            SubcategoryId: $('select[name="subcategoryId"]', this).val(),
            CompanyId: $('#ecompanyToggle').is(':checked') ? $('#ecompanySelect').val() : null,
            AgencyId: $('#eagencyToggle').is(':checked') ? $('#eagencySelect').val() : null
        };

        axios.post('/Brand/UpdateBrand', formData)
            .then(function (res) {
                $('#editBrandModal').modal('hide');
                Swal.fire('Success!', res.data.message, 'success').then(() => location.reload());
            })
            .catch(function (error) {
                Swal.fire('Error!', error.response?.data?.message || 'Something went wrong.', 'error');
            });
    });

    // Toggle logic
    $('#agencyToggle, #companyToggle, #eagencyToggle, #ecompanyToggle').on('change', function () {
        const target = $(this).attr('id').replace('Toggle', 'Select');
        $(`#${target}`).prop('disabled', !$(this).is(':checked'));
    });
});
