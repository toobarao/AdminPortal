document.addEventListener('DOMContentLoaded', function () {
    //const table = $('#basic-datatables').DataTable({
    //    pageLength: 25,
    //    serverSide: false, // Set to true if using server-side API
    //    processing: true,
        //columnDefs: [
        //    { targets: 8, visible: false } // 9th column is hidden (index starts at 0)
        //]
  //  });

    // Status Filter
    //$('#status-filter').on('change', function () {
    //    const selected = $(this).val();
    //    if (selected === 'all') {
    //        table.column(7).search('').draw(); // clear status filter
    //    } else {
    //        table.column(7).search('^' + selected + '$', true, false).draw(); // exact match
    //    }
    //});
    //$.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
    //    const selectedStatus = $('#status-filter').val(); // 'all', 'active', 'inactive'

    //    if (selectedStatus === 'all') return true;

    //    // Get the row DOM node
    //    const rowNode = $('#basic-datatables').DataTable().row(dataIndex).node();

    //    // Find the button with data-active in the Actions column (assumed to be column 7)
    //    const activeValue = $(rowNode).find('.edit-caption-btn').data('active'); // 1 or 0

    //    // Convert to text status
    //    const statusText = activeValue == 1 ? 'active' : 'inactive';

    //    // Match with selected status
    //    return selectedStatus === statusText;
    //});
    //$('#status-filter').on('change', function () {
    //    $('#basic-datatables').DataTable({
    //        scrollY: '60vh',         // ✅ Enables vertical scrolling
    //        scrollCollapse: true,
    //        autoWidth: true,// ✅ Optional: collapses height if fewer rows

    //        pageLength: 25,
    //        lengthMenu: [10, 25, 50, 100],
    //    }).draw();
    //});
    //$('#status-filter').on('change', function () {
    //    dataTable.ajax.reload(); // No reinitialization, just reload
    //});

    // Select2 Init
    $('#brandSelect').select2({ placeholder: 'Select a brand', allowClear: true });
    $('#commercialSelect').select2({ placeholder: 'Select a commercial Type', allowClear: true });
   
  
});

$(document).ready(function () {
    let lastSeenInsertDate = null;
    const dataTable = $('#basic-datatables').DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
        serverSide: true,
        processing: true,
        ajax: {
            url: '/Brand/GetCaptions', // Replace with your route
            type: 'POST',
            data: function (d) {
             

                d.lastSeenInsertDate = lastSeenInsertDate;
               
                d.brandId = $('#brandSelect').val();
                d.status = $('#status-filter').val();
                d.commercialId = $('#commercialSelect').val();
            },
            dataSrc: function (json) {
                // Update lastSeenInsertDate using last record in current response
                const data = json.data;
                if (data.length > 0) {
                    lastSeenInsertDate = data[data.length - 1].createdOn;
                }

                return data;
            }
        },
        columns: [
            { data: 'id' },
            { data: 'name' },
            { data: 'brandName' },
            { data: 'commercialTypeName' },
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
            }, {
                data: 'isActive',
                render: function (data) {
                    return `<input type="checkbox" class="form-check-input" disabled ${data ? 'checked' : ''}>`;
                }
            },
        
            {
                data: null,
                render: function (data, type, row) {
                    return `
                    <div class="btn-group btn-group-sm">
                        <button class="btn btn-secondary  edit-caption-btn"
                       
                        data-id="${data.id}"
                        data-name="${data.name}"
                        data-active="${data.isActive}"
                        data-brand="${data.brandId}"
                        data-commercialtype="${data.commercialTypeId}"


                        title="Edit">
                          <i class="fas fa-edit"></i>
                            Edit
                        </button>
                      
                    </div>
                `;
                }
            }
        ],
      
        responsive: true
    });
    $('#applyFilters').click(function () {
        dataTable.ajax.reload();
    });
    $('#status-filter').on('change', function () {
        dataTable.ajax.reload(); // No reinitialization, just reload
    });
    $('#resetFilters').click(function () {
        $('#filterDate').val('');
        $('#filterStatus').val('');
        $('#filterChannel').val('');
        dataTable.ajax.reload();
    });


    document.getElementById('loadCaptionBtn').addEventListener('click', function () {


        dataTable.ajax.reload();
    });
});