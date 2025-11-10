$(document).on('click', '.show-channels', function () {
	var channels = $(this).data('channels').split(',');
	var user = $(this).data('user');

	$('#channelsModal .modal-title').text(user + " - Channels");

	let html = '<table class="table table-sm table-striped"><thead class="bg-dark "><tr ><th class="text-light" style="text-align:start !important;padding:0 17px !important;">Channel Names</th></tr></thead><tbody>';
	channels.forEach((ch, i) => {
		html += `<tr><td>${ch.trim()}</td></tr>`;
	});
	html += '</tbody></table>';

	$('#channelsContent').html(html);
	$('#channelsModal').modal('show');
});


document.addEventListener('DOMContentLoaded', function () {
	const table = $('#basic-datatables').DataTable({
		scrollY: '60vh',         // ✅ Enables vertical scrolling
		scrollCollapse: true,
		paging:true,
		searching:true,
		autoWidth: false,         // ✅ Optional: collapses height if fewer rows
		pageLength: 25,
		lengthMenu: [10, 25, 50, 100],
		responsive: true
	});
	$.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
		const selectedChannel = $('#status-group').val(); // selected channel ID from dropdown
		if (!selectedChannel) return true; // "All" option → show all rows

		// Find the button inside this row
		const $button = $(table.row(dataIndex).node()).find('.edit-channels');

		// Get the comma-separated channel IDs from button
		const channelIds = $button.data('channel-id').toString().split(',');

		// Check if selected channel exists in that list
		return channelIds.includes(selectedChannel);
	});

	// Trigger filter on dropdown change
	
	$(".edit-channels").click(function (e) {
		e.preventDefault();

		$("#userId").val($(this).data("id"));
		$("#userName").val($(this).data("name"));

		var channelIds = $(this).data("channel-id"); // "5,8,219,289"
		console.log("Selected channels:", channelIds);

		// First clear all previous selections
		$(".channel-checkbox").prop("checked", false);

		if (channelIds) {
			var ids = channelIds.toString().split(","); // ["5","8","219","289"]

			ids.forEach(function (id) {
				$("#channel_" + id.trim()).prop("checked", true);
			});
		}

		$("#editChannelModal").modal("show");
	});
	function getSelectedChannelIdsCsv() {
		return $(".channel-checkbox:checked").map(function () {
			return $(this).val();
		}).get().join(',');
	}
	$("#selectAllChannels").change(function () {
		$(".channel-checkbox").prop("checked", $(this).prop("checked"));
		updatePlaceholder();
	});
	function updatePlaceholder() {
		const checkedLabels = $(".channel-checkbox:checked").map(function () {
			return $("label[for='" + $(this).attr("id") + "']").text();
		}).get();

		const placeholder = checkedLabels.length
			? checkedLabels[0] + (checkedLabels.length > 1 ? " +" : "")
			: "Select Channels";

		$("#channelDropdown").text(placeholder);
	}
	$('#channelSearch').on('keyup', function () {
		var searchTerm = $(this).val().toLowerCase();

		$('.channel-item').each(function () {
			var label = $(this).text().toLowerCase();
			$(this).toggle(label.indexOf(searchTerm) > -1);
		});
	});

	// Optional: Select All functionality
	$('#selectAllChannels').on('change', function () {
		var checked = $(this).is(':checked');
		$('.channel-checkbox').prop('checked', checked);
	});
	$("#channelAssign").click(function (e) {
		e.preventDefault();

		const userId = $("#userId").val();
		const selectedChannelCsv = getSelectedChannelIdsCsv();
		console.log(selectedChannelCsv);

		// Get today's date

		const today = new Date();
		const year = today.getFullYear();          // e.g. 2025
		let month = (today.getMonth() + 1).toString().padStart(2, '0'); // "08" instead of "8"

		// Format as "YYYY-MM"
		const monthYear = `${year}-${month}`;      // e.g. "2025-08"

		console.log(monthYear);

		// Make axios call
		axios.get('/Roster/CheckRosterPosted', {
			params: {
				month: monthYear
			}
		})
			.then(function (response) {
				console.log("Response:", response.data);
				if (response.data.isPosted === false) {
					axios.post('/Roster/AddChannels', {
						userId: userId,
						channelId: selectedChannelCsv,


					}).then(function () {
						Swal.fire({
							text: "Successfully Added"
						});
						$("#editChannelModal").modal("hide");

					}).catch(function (err) {
						console.error("Error adding channels:", err);
					});
				}
				else {
					Swal.fire({
						icon: 'error',
						title: 'Error',
						text: 'Cant Assign Channels.This month roster is already posted'
					});
				}

			})
			.catch(function (error) {
				console.error("Error:", error);
			});







	});



});
