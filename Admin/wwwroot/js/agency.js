// wwwroot/js/agency.js

document.addEventListener("DOMContentLoaded", () => {
	// Edit Agency
	document.querySelectorAll(".edit-agency-btn").forEach(btn => {
		btn.addEventListener("click", () => {
			const id = btn.dataset.id;
			const name = btn.dataset.name;
			const isActive = btn.dataset.active === "true";

			Swal.fire({
				title: 'Edit Agency',
				html: `
					<div>
						<div style="display: flex; align-items: center; gap: 10px;">
							<label style="min-width: 100px;">Agency Id</label>
							<input class="swal2-input" value="${id}" readonly>
						</div><br/>
						<div style="display: flex; align-items: center; gap: 10px;">
							<label style="min-width: 100px;">Agency Name</label>
							<input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter agency name">
						</div><br/>
						<div>
							<input type="checkbox" id="active" ${isActive ? "checked" : ""}>
							<label for="active">Active</label>
						</div>
					</div>
				`,
				showCancelButton: true,
				confirmButtonText: 'Update',
				preConfirm: () => {
					const updatedName = document.getElementById('nameInput').value.trim();
					const updatedActive = document.getElementById('active').checked;

					if (!updatedName) {
						Swal.showValidationMessage('Please enter an agency name');
						return false;
					}
					return { id, name: updatedName, isActive: updatedActive };
				}
			}).then(result => {
				if (result.isConfirmed) {
					
					const data = result.value;
					axios.post('/Brand/UpdateAgency', data)
						.then(res => {
							Swal.fire('Success!', res.data.message, 'success').then(() => location.reload());
						})
						.catch(err => handleValidationError(err));
				}
			});
		});
	});

	// Add Agency
	const addBtn = document.getElementById("add-agency-btn");
	if (addBtn) {
		addBtn.addEventListener("click", () => {
			Swal.fire({
				title: 'Add Agency',
				html: `
					<div>
						<div style="display: flex; align-items: center; gap: 10px;">
							<label style="min-width: 100px;">Agency Name</label>
							<input id="addName" class="swal2-input" placeholder="Enter agency name">
						</div><br/>
						<div>
							<input type="checkbox" id="addActive">
							<label for="addActive">Active</label>
						</div>
					</div>
				`,
				showCancelButton: true,
				confirmButtonText: 'Insert',
				preConfirm: () => {
					const name = document.getElementById('addName').value.trim();
					const isActive = document.getElementById('addActive').checked;

					if (!name) {
						Swal.showValidationMessage('Please enter an agency name');
						return false;
					}
					return { name, isActive };
				}
			}).then(result => {
				if (result.isConfirmed) {
					const data = result.value;
					axios.post('/Brand/AddAgency', data)
						.then(res => {
							Swal.fire('Success!', res.data.message, 'success').then(() => location.reload());
						})
						.catch(err => handleValidationError(err));
				}
			});
		});
	}

	// DataTable and status filter
	const dataTable = $('#basic-datatables').DataTable({
		scrollY: '60vh',         // ✅ Enables vertical scrolling
		scrollCollapse: true,
		autoWidth:true,// ✅ Optional: collapses height if fewer rows
		ordering: false,
		pageLength: 25,
		lengthMenu: [10, 25, 50, 100]
	});


	$('#status-filter').on('change', function () {
		const selected = $(this).val();
		$('#basic-datatables tbody tr').each(function () {
			const status = $(this).data('status');
			$(this).toggle(selected === 'all' || selected === status);
		});
	});
});

function handleValidationError(error) {
	if (error.response && error.response.status === 400 && error.response.data.errors) {
		const errors = error.response.data.errors;
		let message = '';
		for (let key in errors) {
			if (errors.hasOwnProperty(key)) {
				message += errors[key].join('<br>') + '<br>';
			}
		}
		Swal.fire('Validation Error', message, 'error');
	} else {
		Swal.fire('Error!', 'Something went wrong.', 'error');
	}
}
