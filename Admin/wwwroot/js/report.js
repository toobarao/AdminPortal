



    $(document).ready(function () {
           $('#defaultSelect').on('change', function () {
               const selectedValue = $(this).val();
               console.log(selectedValue);

// Handle Non-Benchmark Ads/Program
               if (selectedValue === 'TVC Alert Summary') {
                   console.log("it is hit");
                   console.log($('#tvc-alert'));
                   $('#tvc-alert').removeClass('d-none');
                   console.log($('#tvc-alert'));
        } else {
                   $('#tvc-alert').addClass('d-none');
        }

        // Handle Compaign Relaunch
        if (selectedValue === 'Compaign Relaunch'||selectedValue === 'Unknown [Company/Agency]') {
            $('#compaignRelaunch').removeClass('d-none');
        } else {
            $('#compaignRelaunch').addClass('d-none');
        }
         if (selectedValue === 'Kantaar Logs Upload') {
            $('#kantaarlogs').removeClass('d-none');
        } else {
            $('#kantaarlogs').addClass('d-none');
        }
               if (selectedValue === 'Non-Benchmark Ads/Program') {
            console.log("it is hit");
            console.log($('#tvc-alert'));
         $('#nonBenchmarkOptions').removeClass('d-none');
            console.log($('#tvc-alert'));
        } else {
        $('#nonBenchmarkOptions').addClass('d-none');
        }
    });
         function exportAllData(e, dt, button, config, exportType) {
        const self = this; // <-- capture correct DataTable button context

        const oldStart = dt.settings()[0]._iDisplayStart;

        dt.one('preXhr', function (e, s, data) {
            data.start = 0;
            data.length = 2147483647;

            dt.one('preDraw', function (e, settings) {
                // Use self instead of this
                $.fn.dataTable.ext.buttons[exportType].action.call(self, e, dt, button, config);

                // Restore paging
                dt.one('preXhr', function (e, s, data) {
                    data.start = oldStart;
                });

                setTimeout(dt.ajax.reload, 0);
                return false;
            });
        });

        dt.ajax.reload();
    }



        //$('#generateReport').click(function () {
        //    const reportType = $('#defaultSelect').val();
        //   var header = $("#ReportHeader");

        //    let actionUrl = '';

        //    switch (reportType) {
        //        case 'Program with BM': actionUrl = '/Report/GetProgramWithBM'; header.text("ProgramWithBM Report"); break;
        //        case 'Brands': actionUrl = '/Report/GetBrandReport'; header.text("Brand Report"); break;
        //        case 'Caption with BM': actionUrl = '/Report/CaptionWithBM'; header.text("Caption With BM Reports"); break;
        //        case 'Unknown [Company/Agency]': actionUrl = '/Report/GetUnknownCompanyAgencyData'; header.text("Unknown Company/Agency Data"); break;
        //        case 'Compaign Relaunch': actionUrl = '/Report/GetCompaignRelaunch'; header.text("Compaign Relaunch Report");  break;
        //        case 'TVC Alert Summary': actionUrl = '/Report/GetTVCAlert'; header.text("TVC Alert Report"); break;
        //        case 'Kantaar Logs Upload': actionUrl = '/Report/GetKantaarLogUploads'; header.text("Kantaar Logs Upload Report"); break;
        //        case 'Non-Benchmark Ads/Program': actionUrl = '/Report/GetNonBenchmarkAdsProgram'; header.text("Non-Benchmark Ads/Program Reports");  break;
        //        default: alert("Invalid report selected"); return;
        //    }

        //    const requestData = {
        //        fromDate: $('#fromDate').val(),
        //        toDate: $('#toDate').val()
        //    };

        //    if (actionUrl === '/Report/GetNonBenchmarkAdsProgram') {
        //        requestData.transDate = $('#transDate').val();
        //        requestData.benchmarkType = $("input[name='benchmarkType']:checked").val();
        //    }
        //    if (actionUrl === '/Report/GetUnknownCompanyAgencyData'||actionUrl ==='/Report/GetCompaignRelaunch') {
        //         requestData.workingDate = $('#workingDate').val();

        //    }
        //    if (actionUrl === '/Report/GetTVCAlert' ) {
        //        requestData.workingDate = $('#tworkingDate').val();

        //    }
        //    if (actionUrl === '/Report/GetKantaarLogUploads') {
        //            requestData.transmissionMonth = $('#transmissionmonth').val();

        //    }
        //    if ($.fn.DataTable.isDataTable('#basic-datatables')) {
        //        $('#basic-datatables').DataTable().destroy();
        //        $('#basic-datatables').empty();
        //    }
        //    $('#basic-datatables').DataTable({
        //        processing: true,
        //        serverSide: true,
        //        dom: 'Bfrtip',
        //        buttons: [
        //        'copy',
        //        'csv',
        //            {
        //                extend: 'pdfHtml5',
        //                text: 'PDF',
        //                action: function (e, dt, button, config) {
        //                    exportAllData.call(this, e, dt, button, config, 'pdfHtml5');
        //                }
        //            },
        //            {
        //                extend: 'excelHtml5',
        //                text: 'Excel',
        //                action: function (e, dt, button, config) {
        //                    exportAllData.call(this, e, dt, button, config, 'excelHtml5');
        //                }
        //            },

        //        {
        //            extend: 'print',
        //            text: 'Print',
        //            action: function (e, dt, button, config) {
        //                exportAllData(e, dt, button, config, 'print');
        //            }
        //        }
        //    ],

        //        ajax: {
        //            url: actionUrl,
        //            type: "POST",
        //            dataSrc: function (json) {
        //                // apply dynamic columns once
        //                if (!$.fn.dataTable.isDataTable('#basic-datatables')) {
        //                    $('#basic-datatables').DataTable().clear();
        //                    $('#basic-datatables').DataTable().destroy();
        //                    $('#basic-datatables').DataTable({
        //                        processing: true,
        //                        serverSide: true,
        //                        dom: 'Bfrtip',
        //                        buttons: [
        //                        'copy',
        //                        'csv',
        //                            {
        //                                extend: 'pdfHtml5',
        //                                text: 'PDF',
        //                                action: function (e, dt, button, config) {
        //                                    exportAllData.call(this, e, dt, button, config, 'pdfHtml5');
        //                                }
        //                            },
        //                            {
        //                                extend: 'excelHtml5',
        //                                text: 'Excel',
        //                                action: function (e, dt, button, config) {
        //                                    exportAllData.call(this, e, dt, button, config, 'excelHtml5');
        //                                }
        //                            },

        //                        {
        //                            extend: 'print',
        //                            text: 'Print',
        //                            action: function (e, dt, button, config) {
        //                                exportAllData(e, dt, button, config, 'print');
        //                            }
        //                        }
        //                    ],

        //                        data: json.data,          // feed data directly
        //                        columns: json.columns     // dynamic columns from server
        //                    });
        //                }
        //                return json.data;
        //            },
        //            data: function (d) {
        //                d.fromDate = $('#fromDate').val();
        //                d.toDate = $('#toDate').val();
        //                if (actionUrl === '/Report/GetNonBenchmarkAdsProgram') {
        //                    d.transDate = $('#transDate').val();
        //                    d.benchmarkType = $("input[name='benchmarkType']:checked").val();
        //                }
        //                if (actionUrl === '/Report/GetUnknownCompanyAgencyData' || actionUrl === '/Report/GetCompaignRelaunch') {
        //                    d.workingDate = $('#workingDate').val();
        //                }
        //                if (actionUrl === '/Report/GetKantaarLogUploads') {
        //                    d.transmissionMonth = $('#transmissionmonth').val();
        //                }
        //                if (actionUrl === '/Report/GetTVCAlert') {
        //                    d.workingDate = $('#tworkingDate').val();
        //                }
        //                return d;
        //            }
        //        }
        //    });
        //});
        $('#generateReport').click(function () {
              var header = $("#ReportHeader");
            const reportType = $('#defaultSelect').val();
            let actionUrl = '';

            switch (reportType) {
                case 'Program with BM': actionUrl = '/Report/GetProgramWithBM'; header.text("ProgramWithBM Report"); break;
                case 'Brands': actionUrl = '/Report/GetBrandReport'; header.text("Brand Report"); break;
                case 'Caption with BM': actionUrl = '/Report/CaptionWithBM'; header.text("Caption With BM Reports"); break;
                case 'Unknown [Company/Agency]': actionUrl = '/Report/GetUnknownCompanyAgencyData'; header.text("Unknown Company/Agency Data"); break;
                case 'Compaign Relaunch': actionUrl = '/Report/GetCompaignRelaunch'; header.text("Compaign Relaunch Report"); break;
                case 'TVC Alert Summary': actionUrl = '/Report/GetTVCAlert'; header.text("TVC Alert Report"); break;
                case 'Kantaar Logs Upload': actionUrl = '/Report/GetKantaarLogUploads'; header.text("Kantaar Logs Upload Report"); break;
                case 'Non-Benchmark Ads/Program': actionUrl = '/Report/GetNonBenchmarkAdsProgram'; header.text("Non-Benchmark Ads/Program Reports"); break;
                default: alert("Invalid report selected"); return;
            }
            var requestData = {
                fromDate: $('#fromDate').val(),
                toDate: $('#toDate').val()
            };

            if (actionUrl === '/Report/GetNonBenchmarkAdsProgram') {
                var benchmarkType = $("input[name='benchmarkType']:checked").val();
                requestData.benchmarkType = benchmarkType;  // ✅ correctly add property
            }

            $.ajax({
                url: actionUrl,
                type: "POST",
                data: requestData,
                success: function (response) {
                    if (!response.columns) {
                        alert("Invalid response format (missing columns)");
                        return;
                    }

                    if ($.fn.DataTable.isDataTable('#basic-datatables')) {
                        $('#basic-datatables').DataTable().destroy();
                        $('#basic-datatables').empty();
                    }

                    let theadHtml = '<thead class="bg-dark"><tr>';
                    response.columns.forEach(col => {
                        theadHtml += `<th class="text-light">${col.title}</th>`;
                    });
                    theadHtml += '</tr></thead>';
                    $('#basic-datatables').html(theadHtml);

                    // Defer DataTable init for safe rendering
                    setTimeout(() => {
                        const table = $('#basic-datatables').DataTable({
                            processing: true,
                            serverSide: true,
                            dom: 'Bfrtip',
                                 buttons: [
                                    'copy',
                                    'csv',
                                       {
                                            extend: 'pdfHtml5',
                                            text: 'PDF',
                                            action: function (e, dt, button, config) {
                                                exportAllData.call(this, e, dt, button, config, 'pdfHtml5');
                                            }
                                        },
                                        {
                                            extend: 'excelHtml5',
                                            text: 'Excel',
                                            action: function (e, dt, button, config) {
                                                exportAllData.call(this, e, dt, button, config, 'excelHtml5');
                                            }
                                        },

                                    {
                                        extend: 'print',
                                        text: 'Print',
                                        action: function (e, dt, button, config) {
                                            exportAllData(e, dt, button, config, 'print');
                                        }
                                    }
                                ],

                            ajax: {
                                url: actionUrl,
                                type: "POST",
                                data: function (d) {
                                    d.fromDate = $('#fromDate').val();
                                    d.toDate = $('#toDate').val();

                                    if (actionUrl === '/Report/GetNonBenchmarkAdsProgram') {
                                        d.transDate = $('#transDate').val();
                                        d.benchmarkType = $("input[name='benchmarkType']:checked").val();
                                    }
                                     if (actionUrl === '/Report/GetUnknownCompanyAgencyData'||actionUrl ==='/Report/GetCompaignRelaunch') {
                                        d.workingDate = $('#workingDate').val();

                                    }
                                    if (actionUrl === '/Report/GetKantaarLogUploads') {
                                        d.transmissionMonth = $('#transmissionmonth').val();

                                    }
                                    if (actionUrl === '/Report/GetTVCAlert') {
                                        d.workingDate = $('#tworkingDate').val();
                                    }
                                    return d;
                                }
                            },
                            columns: response.columns
                        });

                        // Force buttons to appear
                        table.buttons().container().appendTo('#basic-datatables_wrapper .col-md-6:eq(0)');
                    }, 100);
                },
                error: function () {
                    alert("Failed to load report");
                }
            });

            

        });

            //$('#basic-datatables').DataTable({
            //    processing: true,
            //    serverSide: true,
            //    dom: 'Bfrtip',
            //    buttons: [
            //    'copy',
            //    'csv',
            //        {
            //            extend: 'pdfHtml5',
            //            text: 'PDF',
            //            action: function (e, dt, button, config) {
            //                exportAllData.call(this, e, dt, button, config, 'pdfHtml5');
            //            }
            //        },
            //        {
            //            extend: 'excelHtml5',
            //            text: 'Excel',
            //            action: function (e, dt, button, config) {
            //                exportAllData.call(this, e, dt, button, config, 'excelHtml5');
            //            }
            //        },

            //    {
            //        extend: 'print',
            //        text: 'Print',
            //        action: function (e, dt, button, config) {
            //            exportAllData(e, dt, button, config, 'print');
            //        }
            //    }
            //],
               
            //    ajax: {
            //        url: actionUrl,
            //        type: "POST",
            //        data: function (d) {
            //            d.fromDate = $('#fromDate').val();
            //            d.toDate = $('#toDate').val();

            //            if (actionUrl === '/Report/GetNonBenchmarkAdsProgram') {
            //                d.transDate = $('#transDate').val();
            //                d.benchmarkType = $("input[name='benchmarkType']:checked").val();
            //            }
            //            if (actionUrl === '/Report/GetUnknownCompanyAgencyData' || actionUrl === '/Report/GetCompaignRelaunch') {
            //                d.workingDate = $('#workingDate').val();

            //            }
            //            if (actionUrl === '/Report/GetKantaarLogUploads') {
            //                d.transmissionMonth = $('#transmissionmonth').val();

            //            }
            //            if (actionUrl === '/Report/GetTVCAlert') {
            //                d.workingDate = $('#tworkingDate').val();
            //            }
            //            return d;

            //        }
            //    }, columns: columns
            //});
                
    //});
         
       

        function formatDateForServer(dateStr) {
        const date = new Date(dateStr);
        return `${date.getFullYear()}/${(date.getMonth() + 1).toString().padStart(2, '0')}/${date.getDate().toString().padStart(2, '0')}`;
    }


    });
