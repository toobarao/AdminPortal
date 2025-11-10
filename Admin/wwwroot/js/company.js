document.addEventListener("DOMContentLoaded", function () {
    let selectedAgencyId = null;

    function serializeData(data) {
        const params = [];
        function buildParams(prefix, obj) {
            if (Array.isArray(obj)) {
                obj.forEach((val, i) => {
                    buildParams(`${prefix}[${i}]`, val);
                });
            } else if (typeof obj === 'object') {
                for (let key in obj) {
                    buildParams(`${prefix}[${key}]`, obj[key]);
                }
            } else {
                params.push(`${encodeURIComponent(prefix)}=${encodeURIComponent(obj)}`);
            }
        }

        for (let key in data) {
            buildParams(key, data[key]);
        }

        return params.join('&');
    }

    const dataTable = $('#basic-datatables').DataTable({
        processing: true,
        serverSide: true,
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
        ajax: function (data, callback) {
            const postData = {
                ...data,
                agencyId: selectedAgencyId,
                status: document.getElementById('status-filter').value
            };

            axios.post('/Brand/GetPagedCompanies', serializeData(postData), {
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded'
                }
            })
                .then(response => callback(response.data))
                .catch(error => {
                    console.error(error);
                    callback({ data: [], recordsTotal: 0, recordsFiltered: 0 });
                });
        },
        columns: [
            { data: 'id' },
            { data: 'name' },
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
            //{ data: 'createdOn' },
            //{ data: 'modifiedOn' },
            {
                data: 'isActive',
                render: function (data) {
                    return `<div class="form-check">
                    <input class="form-check-input" type="checkbox" disabled ${data ? 'checked' : ''} />
                </div>`;
                }
            },
            {
                data: null,
                render: function (data, type, row) {
                    return `<button class="btn btn-secondary edit-company-btn"
                    data-id="${row.id}"
                    data-name="${row.name}"
                    data-agency-id="${row.agencyId}"
                    data-active="${row.isActive}">
                      <i class="fas fa-edit"></i>
                    Edit
                </button>`;
                }
            }
        ]
    });


    // Filter reload
    document.getElementById('status-filter').addEventListener('change', function () {
        dataTable.ajax.reload();
    });

    // Show modal
    document.getElementById('add-company-btn').addEventListener('click', function () {
        $('#addCompanyModal').modal('show');
    });

    // Add Company
    document.getElementById('addCompanyForm').addEventListener('submit', function (e) {
        e.preventDefault();
        const formData = {
            Name: this.querySelector('input[name="companyName"]').value,
            IsActive: this.querySelector('input[name="isActive"]').checked,
            AgencyId: this.querySelector('select[name="agencyId"]').value
        };
        console.log(formData);        // logs the whole object
        console.log(formData.Name);   // logs only the Name field
        console.log(formData.IsActive);
        console.log(formData.AgencyId);
        console.log("companydata");
        console.log(formData.data);
        axios.post('/Brand/AddCompany', formData)
            .then(() => {
                $('#addCompanyModal').modal('hide');
                Swal.fire('Success!', 'Company added successfully.', 'success').then(() => location.reload());
            })
            .catch(error => {
                if (error.response?.status === 400 && error.response?.data?.errors) {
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
            });
    });

    // Edit Company
    document.addEventListener("click", function (e) {
        if (!e.target.classList.contains("edit-company-btn")) return;

        const button = e.target;
        const id = button.dataset.id;
        const name = button.dataset.name;
        const isActive = button.dataset.active === "true" || button.dataset.active === true;
        const selectedAgencyId = button.dataset.agencyId;
        console.log(window.allAgencies);
        const allAgencies = window.allAgencies || [];

        let agencyOptions = allAgencies.map(agency => {
            const selected = agency.id == selectedAgencyId ? 'selected' : '';
            return `<option value="${agency.id}" ${selected}>${agency.name}</option>`;
        }).join('');

        Swal.fire({
            title: 'Edit Company',
            html: `
                <div>
                    <div style="display: flex; flex-direction:row; gap: 3px;">
                        <label class="mt-3">Company Name</label>
                        <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter company name" style="flex: 1;width:100%; margin:0;">
                    </div>
                    <br/>
                    <div style="display: flex; flex-direction:row; gap: 10px;">
                        <label class="mt-2" style="min-width: 100px;">Select Agency</label>
                        <select id="agencyDropdown" class="form-select swal2-input" style="flex: 1;">
                            ${agencyOptions}
                        </select>
                    </div>
                    <br/>
                    <div style="margin-top: 10px;">
                        <input type="checkbox" id="active" ${isActive ? "checked" : ""} style="width: 18px; height: 18px;">
                        <label for="active" style="margin: 0;">Active</label>
                    </div>
                </div>
            `,
            showCancelButton: true,
            confirmButtonText: 'Update',
            preConfirm: () => {
                const updatedName = document.getElementById('nameInput').value.trim();
                const updatedActive = document.getElementById('active').checked;
                const updatedAgencyId = document.getElementById('agencyDropdown').value;

                if (!updatedName) {
                    Swal.showValidationMessage('Please enter a company name');
                    return false;
                }

                return { id, name: updatedName, isActive: updatedActive, agencyId: updatedAgencyId };
            }
        }).then((result) => {
            if (!result.isConfirmed) return;

            const { id, name, isActive, agencyId } = result.value;

            axios.post('/Brand/EditCompany', { id, name, isActive, agencyId })
                .then(() => {
                    Swal.fire('Success!', 'Company updated successfully.', 'success').then(() => {
                        dataTable.ajax.reload();
                    });
                })
                .catch(error => {
                    if (error.response?.status === 400 && error.response?.data?.errors) {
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
                });
        });
    });

    // Agency select2
    $('#selectAgency').select2({
        placeholder: 'Select an agency',
        allowClear: true
    });

    $('#selectAgency').change(function () {
        selectedAgencyId = $(this).val() || null;
        dataTable.ajax.reload();
    });
});
