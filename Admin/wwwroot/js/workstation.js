document.addEventListener("DOMContentLoaded", function () {
    // Initialize DataTable
    if (window.jQuery) {
        $("#basic-datatables").DataTable({
            scrollY: '60vh',         // ✅ Enables vertical scrolling
            scrollCollapse: true,
            autoWidth: true,// ✅ Optional: collapses height if fewer rows

            pageLength: 25,
            lengthMenu: [10, 25, 50, 100],
});
    }

    // Assume workstationTypes is injected globally (e.g., window.workstationTypes = [...];)
    const workstationTypes = window.workstationTypes || [];

    // Status filter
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

    // Show Add Modal
    document.getElementById('add-workstation-btn')?.addEventListener('click', function () {
        $('#addWorkStationModal').modal('show');
    });

    // Add WorkStation Submit
    const addForm = document.getElementById('addWorkStationForm');
    if (addForm) {
        addForm.addEventListener('submit', function (e) {
            e.preventDefault();

            const formData = {
                Name: this.querySelector('input[name="workstationName"]').value,
                Username: this.querySelector('input[name="username"]').value,
                Password: this.querySelector('input[name="password"]').value,
                IP: this.querySelector('input[name="IP"]').value,
                Share: this.querySelector('input[name="share"]').value,
                IsActive: this.querySelector('input[name="isActive"]').checked,
                WorkStationTypeId: this.querySelector('select[name="typeId"]').value,
            };

            axios.post('/WorkStation/AddWorkStation', formData)
                .then(() => {
                    $('#addWorkStationModal').modal('hide');
                    Swal.fire('Success!', 'WorkStation added successfully.', 'success').then(() => {
                        location.reload();
                    });
                })
                .catch(err => {
                    const xhr = err.response;
                    if (xhr.status === 400 && xhr.data?.errors) {
                        const errorList = xhr.data.errors.map(e => `<li>${e}</li>`).join('');
                        Swal.fire({
                            icon: 'warning',
                            title: 'Validation Error',
                            html: `<ul style="text-align: left;">${errorList}</ul>`
                        });
                    } else {
                        Swal.fire('Error!', 'Something went wrong.', 'error');
                    }
                });
        });
    }

    // Edit button click handler
    document.addEventListener('click', function (e) {
        if (e.target.classList.contains('edit-workstation-btn')) {
            const btn = e.target;

            const get = key => btn.dataset[key];

            document.querySelector('#editWorkStationForm input[name="Id"]').value = get("id");
            document.querySelector('#editWorkStationForm input[name="Name"]').value = get("name");
            document.querySelector('#editWorkStationForm input[name="username"]').value = get("username");
            document.querySelector('#editWorkStationForm input[name="password"]').value = get("password");
            document.querySelector('#editWorkStationForm input[name="share"]').value = get("share");
            document.querySelector('#editWorkStationForm input[name="IP"]').value = get("ip");
            document.querySelector('#editWorkStationForm select[name="TypeId"]').value = get("type");

            const isActive = get("active") === "true" || get("active") === true;
            document.querySelector('#editWorkStationForm input[name="isActive"]').checked = isActive;

            $('#editWorkStationModal').modal('show');
        }
    });

    // Edit WorkStation submit
    const editForm = document.getElementById('editWorkStationForm');
    if (editForm) {
        editForm.addEventListener('submit', function (e) {
            e.preventDefault();

            const formData = {
                Id: this.querySelector('input[name="Id"]').value,
                Name: this.querySelector('input[name="Name"]').value,
                Username: this.querySelector('input[name="username"]').value,
                Password: this.querySelector('input[name="password"]').value,
                IP: this.querySelector('input[name="IP"]').value,
                Share: this.querySelector('input[name="share"]').value,
                IsActive: this.querySelector('input[name="isActive"]').checked,
                WorkStationTypeId: this.querySelector('select[name="TypeId"]').value,
            };

            axios.post('/WorkStation/EditWorkStation', formData)
                .then(() => {
                    $('#editWorkStationModal').modal('hide');
                    Swal.fire('Success!', 'WorkStation updated successfully.', 'success').then(() => {
                        location.reload();
                    });
                })
                .catch(err => {
                    const xhr = err.response;
                    if (xhr.status === 400 && xhr.data?.errors) {
                        const errorList = xhr.data.errors.map(e => `<li>${e}</li>`).join('');
                        Swal.fire({
                            icon: 'warning',
                            title: 'Validation Error',
                            html: `<ul style="text-align: left;">${errorList}</ul>`
                        });
                    } else {
                        Swal.fire('Error!', 'Something went wrong.', 'error');
                    }
                });
        });
    }
});
