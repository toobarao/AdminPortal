document.addEventListener("DOMContentLoaded", function () {
    $("#basic-datatables").DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
});

    // Assumes `window.workstations` is assigned from server-side before this script
    const workstations = window.workstations || [];

    // EDIT FEATURE
    document.addEventListener("click", function (e) {
        if (!e.target.classList.contains("edit-FeatureSetting-btn")) return;

        const btn = e.target;
        const id = btn.dataset.id;
        const pc = btn.dataset.pc;
        const folder = btn.dataset.folder;
        const path = btn.dataset.path;

        let selectOptions = `<select id="workstationSelect" class="swal2-input" style="flex: 1; margin: 0;">`;
        workstations.forEach(w => {
            const selected = w.id === pc ? 'selected' : '';
            selectOptions += `<option value="${w.id}" ${selected}>${w.name}</option>`;
        });
        selectOptions += `</select>`;

        Swal.fire({
            title: 'Edit FeatureSetting',
            html: `
                <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label style="min-width: 100px;">FeatureSetting Id</label>
                        <input id="Id" class="swal2-input" value="${id}" readonly style="flex: 1;">
                    </div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label style="min-width: 100px;">Workstation</label>
                        ${selectOptions}
                    </div><br/>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label style="min-width: 100px;">Feature Folder</label>
                        <input id="folderInput" class="swal2-input" value="${folder}" placeholder="Enter feature folder" style="flex: 1;">
                    </div><br/>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label style="min-width: 100px;">Feature Path</label>
                        <input id="pathInput" class="swal2-input" value="${path}" placeholder="Enter feature path" style="flex: 1;">
                    </div>
                </div>
            `,
            showCancelButton: true,
            confirmButtonText: 'Update',
            preConfirm: () => {
                const selectedPC = document.getElementById('workstationSelect').value;
                const folder = document.getElementById('folderInput').value.trim();
                const path = document.getElementById('pathInput').value.trim();

                if (!folder || !path) {
                    Swal.showValidationMessage('Please fill in all required fields');
                    return false;
                }
                return { id, pc: selectedPC, folder, path };
            }
        }).then(result => {
            if (result.isConfirmed) {
                const { id, pc, folder, path } = result.value;

                axios.post('/Channel/EditFeatureSetting', {
                    id: id,
                    workstationid: pc,
                    folder,
                    path
                })
                    .then(() => Swal.fire('Success!', 'FeatureSetting updated successfully.', 'success'))
                    .catch(error => handleAxiosError(error));
            }
        });
    });

    // ADD FEATURE
    document.getElementById("add-FeatureSetting-btn").addEventListener("click", function () {
        let optionsHtml = '';
        workstations.forEach(ws => {
            optionsHtml += `<option value="${ws.id}">${ws.name}</option>`;
        });

        Swal.fire({
            title: 'Add FeatureSetting',
            html: `
                <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label style="min-width: 100px;">Workstation</label>
                        <select id="pcSelect" class="swal2-select" style="flex: 1;">
                            ${optionsHtml}
                        </select>
                    </div><br/>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label style="min-width: 100px;">Feature Folder</label>
                        <input id="folderInput" class="swal2-input" placeholder="Enter feature folder" style="flex: 1;">
                    </div><br/>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label style="min-width: 100px;">Feature Path</label>
                        <input id="pathInput" class="swal2-input" placeholder="Enter feature path" style="flex: 1;">
                    </div>
                </div>
            `,
            showCancelButton: true,
            confirmButtonText: 'Insert',
            preConfirm: () => {
                const pcId = document.getElementById('pcSelect').value;
                const folder = document.getElementById('folderInput').value.trim();
                const path = document.getElementById('pathInput').value.trim();

                if (!folder || !path) {
                    Swal.showValidationMessage('Please enter both folder and path');
                    return false;
                }

                return { pcId, folder, path };
            }
        }).then(result => {
            if (result.isConfirmed) {
                const { pcId, folder, path } = result.value;

                axios.post('/Channel/AddFeatureSetting', {
                    workstationid: pcId,
                    folder,
                    path
                })
                    .then(() => Swal.fire('Success!', 'FeatureSetting added successfully.', 'success'))
                    .catch(error => handleAxiosError(error));
            }
        });
    });

    function handleAxiosError(error) {
        let errorText = 'Something went wrong.';
        if (error.response && error.response.data) {
            const errors = error.response.data;
            errorText = Object.values(errors).flat().join('<br>');
        }
        Swal.fire('Error!', errorText, 'error');
    }
});
