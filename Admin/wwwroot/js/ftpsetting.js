$(document).ready(function () {
    $('#basic-datatables').DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
});

    $(document).on('click', '.edit-FTPSetting-btn', function () {
        const id = $(this).data('id');
        const ftpaddress = $(this).data('pc');
        const folder = $(this).data('folder');
        const username = $(this).data('username');
        const password = $(this).data('password');

        Swal.fire({
            title: 'Edit FTP Setting',
            html: getFtpFormHtml({ id, ftpaddress, folder, username, password, isEdit: true }),
            showCancelButton: true,
            confirmButtonText: 'Update',
            cancelButtonText: 'Cancel',
            preConfirm: collectFtpFormData(id)
        }).then((result) => {
            if (result.isConfirmed) {
                axios.post('/Channel/EditFTPSetting', result.value)
                    .then(() => {
                        Swal.fire('Success!', 'FTPSetting updated successfully.', 'success');
                    })
                    .catch(handleAxiosError);
            }
        });
    });

    $('#add-FTPSetting-btn').click(function () {
        Swal.fire({
            title: 'Add FTPSetting',
            html: getFtpFormHtml({ isEdit: false }),
            showCancelButton: true,
            confirmButtonText: 'Insert',
            cancelButtonText: 'Cancel',
            preConfirm: collectFtpFormData()
        }).then((result) => {
            if (result.isConfirmed) {
                axios.post('/Channel/AddFTPSetting', result.value)
                    .then(() => {
                        Swal.fire('Success!', 'FTPSetting added successfully.', 'success');
                    })
                    .catch(handleAxiosError);
            }
        });
    });
});

function getFtpFormHtml({ id = '', ftpaddress = '', folder = '', username = '', password = '', isEdit = false }) {
    return `
        ${isEdit ? `
        <div style="display: flex; align-items: center; gap: 10px;">
            <label style="min-width: 100px;">FTPSetting Id</label>
            <input id="Id" class="swal2-input" value="${id}" readonly style="flex: 1;">
        </div><br/>` : ''}
        <div style="display: flex; align-items: center; gap: 10px;">
            <label style="min-width: 100px;">FTP Address</label>
            <input id="FTPAddressInput" class="swal2-input" value="${ftpaddress}" placeholder="Enter ftp address" style="flex: 1;">
        </div><br/>
        <div style="display: flex; align-items: center; gap: 10px;">
            <label style="min-width: 100px;">FTP Folder</label>
            <input id="folderInput" class="swal2-input" value="${folder}" placeholder="Enter ftp folder" style="flex: 1;">
        </div><br/>
        <div style="display: flex; align-items: center; gap: 10px;">
            <label style="min-width: 100px;">UserName</label>
            <input id="usernameInput" class="swal2-input" value="${username}" placeholder="Enter username" style="flex: 1;">
        </div><br/>
        <div style="display: flex; align-items: center; gap: 10px;">
            <label style="min-width: 100px;">Password</label>
            <input id="passwordInput" class="swal2-input" value="${password}" placeholder="Enter password" style="flex: 1;">
        </div><br/>
    `;
}

function collectFtpFormData(id = null) {
    return () => {
        const username = document.getElementById('usernameInput').value.trim();
        const ftpAddress = document.getElementById('FTPAddressInput').value.trim();
        const folder = document.getElementById('folderInput').value.trim();
        const password = document.getElementById('passwordInput').value.trim();

        if (!username || !ftpAddress || !folder || !password) {
            Swal.showValidationMessage('Please enter all fields');
            return false;
        }

        const data = { Username: username, FTPAddress: ftpAddress, Folder: folder, Password: password };
        if (id) data.Id = id;
        return data;
    };
}

function handleAxiosError(error) {
    if (error.response && error.response.status === 400 && error.response.data) {
        let errorMessages = '';
        if (Array.isArray(error.response.data.errors)) {
            errorMessages = error.response.data.errors.join('<br>');
        } else {
            errorMessages = Object.values(error.response.data).flat().join('<br>');
        }
        Swal.fire('Validation Error!', errorMessages, 'error');
    } else {
        Swal.fire('Error!', 'Something went wrong.', 'error');
    }
}
