$(document).ready(function () {

    //generate and clone btn availablity script

    const $monthInput = $('#monthYear');
    const $generateBtn = $('#generateBtn');
    const $cloneBtn = $('#cloneBtn');

    function toggleButtons() {
        const selectedValue = $monthInput.val(); // Format: yyyy-MM
        if (!selectedValue) return;

        const [selectedYear, selectedMonth] = selectedValue.split('-').map(Number);
        const selectedDate = new Date(selectedYear, selectedMonth - 1);

        const today = new Date();
        const currentYear = today.getFullYear();
        const currentMonth = today.getMonth(); // 0-indexed

        // Allow all months before or equal to the current month
        const isPastOrCurrentMonth =
            selectedYear < currentYear ||
            (selectedYear === currentYear && selectedMonth - 1 <= currentMonth);

        if (isPastOrCurrentMonth) {
            $generateBtn.removeClass('d-none');
            $cloneBtn.removeClass('d-none');
        } else {
            $generateBtn.addClass('d-none');
            $cloneBtn.addClass('d-none');
        }
    }

    function toggleRosterButtons() {
        const isPosted = $("#isposted").val() === "true";
        const isClosed = $("#isclosed").val() === "true";

        const $submitBtn = $("#submitRosterBtn");
        const $closeBtn = $("#closeRosterBtn");

        // Hide both first
        $submitBtn.addClass("d-none");
        $closeBtn.addClass("d-none");

        if (!isPosted) {
            $submitBtn.removeClass("d-none"); // Show "Submit Roster"
        } else if (isPosted && !isClosed) {
            $closeBtn.removeClass("d-none"); // Show "Close Roster"
        }
    }

    toggleButtons(); // initial check
    $monthInput.on('change', toggleButtons); // bind change event

    //script end

    const $input = $("#monthYear");

    const $roster = $("#rostertable");


    $cloneBtn.on("click", function () {
        const [year, month] = $input.val().split("-").map(Number);

        axios.get("/Roster/CheckRosterPosted", {
            params: {
                month: $input.val()
            }
        }).then(function (res) {
            // Logs: { success: true, isPosted: true/false, isClosed: true/false }

            let isPosted = res.data.isPosted;
            let isClosed = res.data.isClosed;


            let message = [];
            if (isPosted) {
                message.push("This roster is already posted.You can not Clone it");
            }
            if (isClosed) {
                message.push("This roster is already closed.You can not Clone it");
            }
            message.join("");

            if (message.length > 0) {
                // For example, show an alert or return the messages

                Swal.fire({
                    title: "Roster Clone Error",
                    text: message

                });

            }
            else {
                let prevMonth = month - 1;
                let prevYear = year;
                if (prevMonth === 0) {
                    prevMonth = 12;
                    prevYear = year - 1;
                }

                const formattedMonth = String(prevMonth).padStart(2, '0');
                const preMonthYear = `${prevYear}-${formattedMonth}`;
                var formData = new FormData();
                formData.append("monthYear", preMonthYear);
                formData.append("option", 2);

                const data = {
                    monthYear: preMonthYear,
                    option: 2
                };


                axios.post('/Roster/GenerateRoster', formData)
                    .then((res) => {
                        console.log(res.data);
                        const data = res.data;
                        const tables = data.rosterTables;
                        console.log(tables);
                        if (!tables || tables.length === 0) {
                            $("#rostertable").html("<p>No data available</p>");
                            return;
                        }

                        const dayCount = tables[0].duties.length;
                        const days = getMonthDaysNames(res.data.rosterInfo.monthTitle);

                        // Begin building the table
                        let html = `
            <table class="table table-striped roster-table">
                <thead class="bg-dark">
                    <tr>
                     <th></th>  <th></th>  <th></th>
                       `;

                        // Generate date columns dynamically (1 to dayCount)
                        for (let f = 1; f <= dayCount; f++) {
                            html += `<th class="text-light px-2"> ${days[f - 1]} </th >`;
                        }

                        html += `</tr><tr> <th class="sticky-col first-col text-light">Name</th>
                        <th class="sticky-col second-col text-light">Channel Assigned</th>
                        <th class="sticky-col second-col text-light">Transfer Channel</th>
               `;
                        for (let i = 1; i <= dayCount; i++) {
                            html += `<th class="text-light px-2"> ${i} </th >`;
                        }

                        html += `
                </tr> </thead><tbody>`;


                        // Loop through each user row
                        tables.forEach(item => {
                            html += `<tr data-userid="${item.id}">
                        <td class="sticky-col first-col text-light">${item.username}</td>
                        <td class="sticky-col second-col text-light">
                            <button class="btn btn-secondary edit-channelassign-btn"
                                    data-id="${item.id}"
                                    data-name="${item.username}"
                                    type="button">
                                <i class="fas fa-edit"></i>
                            </button>
                        </td>
                        <td class="sticky-col second-col text-light">
                            <button class="btn btn-secondary edit-channeltransfer-btn"
                                    data-id="${item.id}"
                                    data-name="${item.username}"
                                    type="button">
                                <i class="fas fa-edit"></i>
                            </button>
                        </td>`;

                            // Add duties
                            item.duties.forEach(duty => {
                                if (duty === "R") {
                                    html += `<td class="duty-cell text-light bg-danger">${duty}</td>`;
                                } else {
                                    html += `<td class="duty-cell text-light bg-success">${duty}</td>`;
                                }
                            });

                            html += `</tr>`;
                        });

                        html += `</tbody></table>`;

                        // Inject table into DOM
                        var isposted = res.data.rosterInfo.isPosted;
                        var isclosed = res.data.rosterInfo.isClosed;
                        var monthtitle = res.data.rosterInfo.monthTitle;
                        console.log(isposted);
                        console.log(res.data.rosterInfo);
                        console.log(monthtitle);
                        $("#rostertable").html(html);
                        $("#isposted").val(isposted);
                        $("#isclosed").val(isclosed);
                        $("#rostermonth").val(monthtitle);

                        // Create a Date object using the string (add "-01" to make it a valid date)
                        const dateObj = new Date(`${monthtitle}-01`);

                        // Format to "August 2025"
                        const formattedTitle = dateObj.toLocaleDateString('en-US', {
                            year: 'numeric',
                            month: 'long'
                        });
                        $("#title").text("Set Roster Of " + formattedTitle);
                        toggleRosterButtons();
                    })
                    .catch((err) => {
                        Swal.fire({
                            title: "Error",
                            text: "Previous Month Roster is not Posted Yet"
                        })
                    });
            }

        });


    });

    function checkMonth() {
        const selected = $input.val();
        const currentMonth = new Date().toISOString().slice(0, 7);

        if (selected !== currentMonth) {
            $cloneBtn.removeClass("d-none");
        } else {
            $cloneBtn.addClass("d-none");
        }
    }

    function getSelectedChannelIdsCsv() {
        return $(".channel-checkbox:checked").map(function () {
            return $(this).val();
        }).get().join(',');
    }

    $("#selectAllChannels").change(function () {
        $(".channel-checkbox").prop("checked", $(this).prop("checked"));
        updatePlaceholder();
    });

    $(".channel-checkbox").change(function () {
        const all = $(".channel-checkbox").length;
        const checked = $(".channel-checkbox:checked").length;

        $("#selectAllChannels").prop("checked", all === checked);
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
    $('#channelQuickSearch').on('keyup', function () {
        var searchTerm = $(this).val().toLowerCase();

        $('.channel-item').each(function () {
            var label = $(this).text().toLowerCase();
            $(this).toggle(label.indexOf(searchTerm) > -1);
        });
    });
    $('#channelSearch').on('keydown', function (e) {
        if(e.key=="Enter")
        e.preventDefault();
     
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
    // Close dropdown on outside click
    $(document).on("click", function (e) {
        if (!$(e.target).closest(".dropdown").length) {
            $(".dropdown-menu").removeClass("show");
        }
    });
    $(document).on("click", "#submitRosterBtn", function (e) {
        console.log("it is clicked");
        e.preventDefault();
        const monthYear = $input.val();
        console.log(monthYear);
        const userRosters = [];

        $(".roster-table tbody tr").each(function () {
            const userId = $(this).data("userid");
            const duties = [];

            $(this).find("td.duty-cell").each(function () {
                duties.push($(this).text().trim());
            });

            userRosters.push({
                userId: userId,
                duties: duties
            });
        });


        const rosterData = {
            monthYear: monthYear,
            userRosters: userRosters
        };
        console.log(rosterData);
        //axios.post('/Roster/SubmitRoster', rosterData, {
        //    headers: {
        //        'Content-Type': 'application/json'
        //    }
        //})
        //    .then(response => {
        //        console.log(response.data);
        //    })
        //    .catch(error => {
        //        console.error(error);
        //    });


        axios.post('/Roster/SubmitRoster', rosterData, {
            headers: {
                'Content-Type': 'application/json'
            }
        })
            .then(function (response) {
                if (response.data.success) {
                    Swal.fire("Success", response.data.message, "success");
                    $("#rostermonth").val(response.data.rosterMonth);
                    $("#isposted").val(response.data.isPosted);
                    $("#isclosed").val(response.data.isClosed);
                } else {
                    Swal.fire("Submit Error", response.data.message, "warning");
                    $("#rostermonth").val(response.data.rosterMonth);

                    $("#isposted").val(response.data.isPosted);
                    console.log(response.isPosted);
                    $("#isclosed").val(response.data.isClosed);
                }
                toggleRosterButtons();
            })
            .catch(function (error) {
                console.error("Submission error:", error);
                Swal.fire("Error", "Something went wrong while submitting the roster.", "error");
            });

        // $('form[asp-action="SubmitRoster"]').submit();
    }
    );
    $(function () {
        // Toggle dropdown menu on button click
        $('#channelDropdown').on('click', function (e) {
            e.stopPropagation(); // prevent the event from bubbling up
            $(this).next('.dropdown-menu').toggleClass('show');
        });

        // Hide dropdown when clicking outside
        $(document).on('click', function (e) {
            if (!$(e.target).closest('.dropdown').length) {
                $('.dropdown-menu').removeClass('show');
            }
        });
    });
    $("#channelDropdown").on("click", function () {
        $(".dropdown-menu").toggleClass("show");
    });
    function getMonthDaysNames(monthStr) {
        const [year, month] = monthStr.split('-').map(Number);
        const daysInMonth = new Date(year, month, 0).getDate(); // get last day of the month
        const dayNames = ["Sun", "Mon", "Tues", "Wed", "Thur", "Fri", "Sat"];

        const result = [];
        for (let day = 1; day <= daysInMonth; day++) {
            const date = new Date(year, month - 1, day);
            result.push(dayNames[date.getDay()]);
        }

        return result;
    }

    $("#generateRoster").submit(function (e) {
        e.preventDefault();
        console.log("it is clicked");

        const formData = new FormData(this);
        formData.append("option", 1);

        axios.post('/Roster/GenerateRoster', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        })
            .then((res) => {
                console.log(res.data);
                const data = res.data;
                const tables = data.rosterTables;
                const days = getMonthDaysNames(res.data.rosterInfo.monthTitle);
                console.log(tables);
                if (!tables || tables.length === 0) {
                    $("#rostertable").html("<p>No data available</p>");
                    return;
                }

                const dayCount = tables[0].duties.length;

                // Begin building the table
                let html = `
            <table class="table table-striped roster-table">
                <thead class="bg-dark">
                    <tr>
                     <th class="row1"></th>  <th class="row1"></th>  
                       `;

                // Generate date columns dynamically (1 to dayCount)
                for (let f = 1; f <= dayCount; f++) {
                    html += `<th class="text-dark sticky-col row1"> ${days[f - 1]} </th >`;
                }

                html += `</tr><tr> <th class="sticky-col  first-col row2 text-dark ">Name</th>
                        <th class="sticky-col second-col row2 text-dark ">Channel Actions</th>
                       
                       
               `;
                for (let i = 1; i <= dayCount; i++) {
                    html += `<th class="text-dark px-2 row2"> ${i} </th >`;
                }

                html += `
                </tr> </thead><tbody>`;




                // Loop through each user row
                tables.forEach(item => {
                    html += `<tr data-userid="${item.id}">
                        <td class="sticky-col first-col text-light">${item.username}</td>
                        <td class="sticky-col second-col text-light mx-1">
                            <button class="btn btn-primary   edit-channelassign-btn"
                                    data-id="${item.id}"
                                    data-name="${item.username}"
                                    type="button">
                                <i class="fas fa-edit"></i>Assign
                            </button>
                       
                            <button class="btn btn-warning text-light edit-channeltransfer-btn mx-1"
                                    data-id="${item.id}"
                                    data-name="${item.username}"
                                    type="button">
                                <i class="fas fa-exchange-alt"></i>Transfer
                            </button>
                      
                            <button class="btn btn-secondary  edit-quicktransfer-btn mx-1"
                                    data-id="${item.id}"
                                    data-name="${item.username}"
                                    type="button">
                                <i class="fas fa-forward"></i>Quick
                            </button>
                        </td>



                        `;

                    // Add duties
                    item.duties.forEach(duty => {
                        if (duty === "R") {
                            html += `<td class="duty-cell text-light bg-danger">${duty}</td>`;
                        } else {
                            html += `<td class="duty-cell text-light bg-success">${duty}</td>`;
                        }
                    });

                    html += `</tr>`;
                });

                html += `</tbody></table>`;

                // Inject table into DOM
                var isposted = res.data.rosterInfo.isPosted;
                var isclosed = res.data.rosterInfo.isClosed;
                var monthtitle = res.data.rosterInfo.monthTitle;
                console.log(isposted);
                console.log(res.data.rosterInfo);
                console.log(monthtitle);
                $("#rostertable").html(html);
                $("#isposted").val(isposted);
                $("#isclosed").val(isclosed);
                $("#rostermonth").val(monthtitle);
                const dateObj = new Date(`${monthtitle}-01`);

                // Format to "August 2025"
                const formattedTitle = dateObj.toLocaleDateString('en-US', {
                    year: 'numeric',
                    month: 'long'
                });
                $("#title").text("Set Roster Of " + formattedTitle);
                toggleRosterButtons();
            })
            .catch((error) => {
                console.error("Error generating roster:", error);
            });
    });

    $(document).on("click", "#closeRosterBtn", function () {


        var rostermonth = $("#rostermonth").val();
        axios.post(`/Roster/CloseRoster?rosterMonth=${rostermonth}`)
            .then(function (response) {
                const data = response.data;

                Swal.fire(
                    data.success ? "Success" : "Warning",
                    data.message,
                    data.success ? "success" : "warning"
                );

                // Only set values if they exist in the response
                if (data.rosterMonth !== undefined) {
                    $("#rostermonth").val(data.rosterMonth);
                }
                if (data.isPosted !== undefined) {
                    $("#isposted").val(data.isPosted);
                }
                if (data.isClosed !== undefined) {
                    $("#isclosed").val(data.isClosed);
                }
                toggleRosterButtons();
            });

    })


    $(document).on("click", "#channelAssign",
        function (e) {
            e.preventDefault();

            var isposted = $("#isposted").val();




            if (isposted === "false") {
                const userId = $("#userId").val();
                const selectedChannelCsv = getSelectedChannelIdsCsv();
                console.log(selectedChannelCsv);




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
        }

    );


    $(document).on("click", ".edit-channelassign-btn", function (e) {
        e.preventDefault();
        var isposted = $("#isposted").val().toLowerCase() === "true";
        const input = $("#rostermonth").val();
        if (isposted) {
            Swal.fire({
                title: "Roster Posted",
                text: 'Roster Posted! cannot change channel assigment'
            });


        }
        if (!isposted) {   //console.log("we are here"); 
            const id = $(this).data("id");
            const name = $(this).data("name");
            const month = input;

            $("#userId").val(id);
            $("#userName").val(name);
            $("#assignmonth").val(input);

            console.log(id);
            console.log(input);
            axios.get('/Roster/GetUserAssignChannel', {
                params: { UserId: id }
            }).then(function (res) {
                console.log(res.data);
                const ids = res.data?.toString().split(',').map(s => s.trim()).filter(Boolean);
                console.log(ids);

                $('.channel-checkbox').each(function () {
                    this.checked = ids.includes(this.value);
                });

                const allChecked = $('.channel-checkbox').length > 0 &&
                    $('.channel-checkbox').toArray().every(cb => cb.checked);

                $('#selectAllChannels').prop('checked', allChecked);
                //const allCheckboxes = $(".channel-checkbox");

                //// Uncheck everything first
                //allCheckboxes.prop("checked", false);

                //if (ids.length > 0) {
                //    // Check the ones that are in ids
                //    ids.forEach(id => {
                //        const checkbox = $(`#channel_${id}`);
                //        checkbox.prop("checked", true);
                //    });

                //    // Update button label with first matched channel name
                //    const firstChecked = $(`#channel_${ids[0]}`);
                //    if (firstChecked.length) {
                //        const channelName = firstChecked.data("name") || firstChecked.next("label").text();
                //        $("#channelDropdown").text(channelName);
                //    } else {
                //        $("#channelDropdown").text("Select Channels");
                //    }

                //} else {
                //    console.log("this part runs");
                //    // No channels assigned
                //    $("#channelDropdown").text("Select Channels");
                //}

                // Update channel table
                const assignedChannels = window.channels.filter(c => ids.includes(c.id.toString()));
                $('#channel').empty();
                $.each(assignedChannels, function (index, channel) {
                    $('#channel').append('<tr><td>' + channel.name + '</td></tr>');
                });
            });



            //axios.get('/Roster/GetUserAssignChannel', {
            //    params: { UserId: id}
            //}).then(function (res) {
            //    console.log("res.data:", res.data); // should be "2" or "2,4"
            //    const ids = res.data?.toString().split(',').map(s => s.trim()).filter(Boolean);

            //  //  const ids = res.data?.split(',').map(s => s.trim()).filter(Boolean); 

            //    console.log(ids);
            //    const assignedChannels = window.channels.filter(channel => ids.includes(channel.id.toString()));

            //    // Clear previous table rows
            //    $('#channel').empty();

            //    // Append each assigned channel to the table body
            //    $.each(assignedChannels, function (index, channel) {
            //        $('#channel').append('<tr><td>' + channel.name + '</td></tr>');
            //    });

            //    console.log(ids);
            //    if (ids.length > 0) {
            //        // 1. Uncheck all first
            //        $(".channel-checkbox").prop("checked", false);
            //      //  $("#channel").

            //        // 2. Check only those matching the IDs
            //        ids.forEach(id => {
            //            $(`#channel_${id}`).prop("checked", true);
            //        });

            //        // 3. Set button label to first selected channel's label
            //        const firstLabel = $(`#channel_${ids[0]}`).next("label").text();
            //        $("#channelDropdown").text(firstLabel);
            //    } else {
            //        // No channels assigned — reset
            //        $(".channel-checkbox").prop("checked", false);
            //        $("#channelDropdown").text("Select Channels");
            //    }
            //});

            $("#editChannelModal").modal("show");
        }
    });
    $(document).on("click", ".edit-quicktransfer-btn", function (e) {
        e.preventDefault();
        
     
        console.log("it is clicked");
        var isposted = $("#isposted").val().toLowerCase() === "true";

        var isclosed = $("#isclosed").val().toLowerCase() === "false";

        if (!isclosed) {
            Swal.fire({
                title: "Roster Closed",
                text: 'Roster Closed! cannot transfer channel'
            });
        }
        if (!isposted) {
            Swal.fire({
                title: "Roster Not Posted",
                text: 'Roster is Not Posted! cannot transfer channel'
            });
        }
        if (isposted && isclosed) {
            
            axios.get('/Roster/GetUserAssignChannel', {
                params: { UserId: $(this).data("id") }
            })
                .then(function (res) {
                    $("#quickTransferBy").val($(this).data("id"));
                    $("#quickTransferByName").val($(this).data("name"));
                   
                    console.log($(this).data("id"));
                    const ids = res.data?.toString().split(',').map(s => s.trim()).filter(Boolean);

                    // Assuming window.channels = [{id: 1, name: "Geo"}, {id: 2, name: "ARY"}, ...]
                    const assignedChannels = window.channels.filter(channel => ids.includes(channel.id.toString()));

                    const $channelList = $("#quickchannelList");
                    $channelList.empty(); // clear old list

                    window.channels.forEach(channel => {
                      
                        const li = `
                                    <li class="channel-item">
                                        <div class="form-check px-2 py-0">
                                            <input class="form-check-input channel-checkbox border-black"
                                                   type="checkbox"
                                                   name="channelIds"
                                                   value="${channel.id}"
                                                   id="channel_${channel.id}"
                                                  >
                                            <label class="form-check-label" for="channel_${channel.id}">
                                                ${channel.name}
                                            </label>
                                        </div>
                                    </li>`;
                        $channelList.append(li);
                    });
                const selectedUserId = $(this).data("id"); // this refers to your button

                const users = window.users || []; // all available users
                const filteredUsers = users.filter(user => user.id.toString() !== selectedUserId.toString());

                    const $select = $("#quickTransferTo");
                $select.empty(); // clear any existing options

                filteredUsers.forEach(user => {
                    $select.append(`<option value="${user.id}">${user.name}</option>`);
                });
            }.bind(this)); // bind 'this' so $(this).data("id") works inside axios callback
               
          

            var transferModal = $("#quickTransferModal");
            transferModal.modal("show");
        }



    });
    $("#quickTransferForm").on("submit", function (e) {
        e.preventDefault();

        const formDataArray = $(this).serializeArray();
        console.log("Raw form data:", formDataArray);

        // Build a plain object
        const formDataObj = {};
        const channels = [];

        formDataArray.forEach(item => {
            if (item.name === "channelIds") {
                channels.push(item.value); // collect channel ids
            } else {
                formDataObj[item.name] = item.value; // normal fields
            }
        });
        if (channels.length === 0) {
            Swal.fire({
                title: "Error",
                text: "Please select at least one channel.",
                icon:"error"

            });
          
            return; // stop here, don't send
        }

        // join channels into comma-separated string
        formDataObj.Channels = channels.join(",");

        console.log("Processed form data:", formDataObj);

        // Send via axios
        axios.post("/Roster/QuickTransfer", formDataObj)
            .then(res => {
                Swal.fire({
                    title: "Success",
                    text: "Transferred channels Succesfully",
                    icon:"success"

                });
                $("#quickTransferModal").modal("hide");

                
            })
            .catch(err => {
                Swal.fire({
                    title: "Error",
                    icon: "error",
                    text: "Error in  Channel Transferring"
                });
               
            });
    });

    $(document).on("click", ".edit-channeltransfer-btn", function (e) {
        const transferFromId = Number($(this).data("id"));
        console.log("it is clicked");
        var username = $(this).data("name");
        var isposted = $("#isposted").val().toLowerCase() === "true";

        var isclosed = $("#isclosed").val().toLowerCase() === "false";

        if (!isclosed) {
            Swal.fire({
                title: "Roster Closed",
                text: 'Roster Closed! cannot transfer channel'
            });
        }
        if (!isposted) {
            Swal.fire({
                title: "Roster Not Posted",
                text: 'Roster is Not Posted! cannot transfer channel'
            });
          
        }
        console.log("it is user id:", $(this).data("id"));
        if (isposted && isclosed) {
            $("#transferuserId").val($(this).data("id"));
            $("#transferfrom").val($(this).data("name"));
            axios.get('/Roster/GetUserAssignChannel', {
                params: { UserId: $(this).data("id") }
            })

                .then(function (res) {
                    const ids = res.data?.toString().split(',').map(s => s.trim()).filter(Boolean);
                    const assignedChannels = window.channels.filter(channel => ids.includes(channel.id.toString()));

                    const channelCards = document.getElementById("channelCards");
                    channelCards.innerHTML = "";

                    // Make sure users list is available
                    const users = window.users || []; // Or filter like before

                    assignedChannels.forEach(channel => {
                        // Column
                        const col = document.createElement("div");
                        col.className = "col";

                        // Card
                        const card = document.createElement("div");
                        card.className = "card p-2 h-100 b-1 border-black";

                        // Channel name
                        const title = document.createElement("h6");
                        title.className = "channel-name";
                        title.textContent = channel.name;

                        // Dropdown container
                        const dropdown = document.createElement("div");
                        dropdown.className = "dropdown";

                        // Toggle button
                        const toggleBtn = document.createElement("button");
                        toggleBtn.className = "btn btn-secondary dropdown-toggle";
                        toggleBtn.type = "button";
                        toggleBtn.id = `dropdownMenu_${channel.id}`;
                        toggleBtn.setAttribute("data-bs-toggle", "dropdown");
                        toggleBtn.setAttribute("aria-expanded", "false");
                        toggleBtn.textContent = "Select Users";

                        // Dropdown menu
                        const dropdownMenu = document.createElement("ul");
                        dropdownMenu.className = "dropdown-menu py-2";
                        dropdownMenu.setAttribute("aria-labelledby", toggleBtn.id);
                        dropdownMenu.style.maxHeight = "209px";
                        dropdownMenu.style.overflowY = "auto";
                        dropdownMenu.style.overflowX = "hidden";

                        // Search box
                        const searchItem = document.createElement("li");
                        searchItem.innerHTML = `
                                                <input type="text" class="form-control form-control-sm m-2" placeholder="Search user...">
                                            `;
                        dropdownMenu.appendChild(searchItem);

                        // Add users
                        users.forEach(user => {
                            const listItem = document.createElement("li");
                            listItem.className = "user-item";
                            listItem.innerHTML = `
                                                    <div class="form-check py-0">
                                                        <input class="form-check-input border-black b-1" type="checkbox" value="${user.id}" id="user_${channel.id}_${user.id}">
                                                        <label class="form-check-label username-label" for="user_${channel.id}_${user.id}">
                                                            ${ user.name}
                                                        </label>
                                                    </div>
                                                `;
                            dropdownMenu.appendChild(listItem);
                        });

                        // Filtering logic
                        searchItem.querySelector("input").addEventListener("keyup", function () {
                            const filter = this.value.toLowerCase();
                            dropdownMenu.querySelectorAll(".user-item").forEach(item => {
                                const text = item.querySelector(".username-label").textContent.toLowerCase();
                                item.style.display = text.includes(filter) ? "" : "none";
                            });
                        });

                        // Build dropdown
                        dropdown.appendChild(toggleBtn);
                        dropdown.appendChild(dropdownMenu);

                        // Build card
                        card.appendChild(title);
                        card.appendChild(dropdown);
                        col.appendChild(card);

                        // Append card to container
                        channelCards.appendChild(col);
                    });
                });


            console.log("it is transferuser val:", $("#transferuserId").val());
            $("#editChannelTransferModal").modal("show");
        }
    });
    $("#userDetailsBtn").click(function () {

        var detailModal = $("#userDetailModal");
        detailModal.modal("show");

    });
    //$(document).on("click", function () {
    //    var detailModal = $("#userDetailModal");
    //    detailModal.modal("show");
    //});
    $("#channelTransfer").click(function (e) {
        e.preventDefault();

        const input = $("#rostermonth").val();
        const transferFromUser = $("#transferuserId").val();
        const rosterDate = $("#transferdate").val();
        const transferReason = $("#Reason").val();
        let msg = [];

        // Get year/month validation
        // const [inputYear, inputMonth] = input.split('-');
        const [rosterYear, rosterMonth, rosterDay] = rosterDate.split('-');
        const rosterDateObj = new Date(rosterYear, rosterMonth - 1, rosterDay);

        const today = new Date();
        today.setHours(0, 0, 0, 0);

        const yesterday = new Date(today);
        yesterday.setDate(today.getDate() - 1);
        const currentYear = today.getFullYear().toString();
        const currentMonth = String(today.getMonth() + 1).padStart(2, '0');

        const [inputYear, inputMonth] = input.split('-');

        if (
            !rosterDate ||
            rosterYear !== currentYear ||
            rosterMonth !== currentMonth ||
            (rosterDateObj.getTime() !== today.getTime() &&
                rosterDateObj.getTime() !== yesterday.getTime())
        ) {
            msg.push("Roster date must match current month and be today or one day before.");
            // Swal.fire("Invalid Date", "Roster date must match selected month and be today or one day before.", "error");
            //  return;
        }



        // Collect FormData from the form
        const formElement = $("#addTransferForm")[0];
        const formData = new FormData(formElement);

        // ✅ Build channel-to-user mapping
        const channelToUsersMap = {};

        document.querySelectorAll("#channelCards .card").forEach(card => {
            const channelName = card.querySelector(".channel-name").textContent.trim();
            const channelId = window.channels.find(ch => ch.name === channelName)?.id; // safer way if id not directly in DOM

            const selectedUserIds = [];
            card.querySelectorAll("input[type='checkbox']:checked").forEach(chk => {
                selectedUserIds.push(chk.value);
            });

            if (selectedUserIds.length > 0) {
                channelToUsersMap[channelId] = selectedUserIds;
            }
        });

        // Validation
        if (!Object.keys(channelToUsersMap).length) {
            msg.push("Please select a channel to transfer to another user.");
        }

        //const channelToUsersMap = {};

        //$("#userChannels tr").each(function () {
        //    const channelId = $(this).find("td:first").data("id");
        //    const channelName = $(this).find("td:first").text();
        //    const selectedUserIds = [];

        //    $(this).find("input[type='checkbox']:checked").each(function () {
        //        selectedUserIds.push($(this).val());
        //    });

        //    if (selectedUserIds.length > 0) {
        //        channelToUsersMap[channelId] = selectedUserIds;
        //    }
        //    else {

        //    }
        //});
        //if (!Object.keys(channelToUsersMap).length) {
        //    msg.push("Please select a channel to transfer to another user.");

        //}

        // console.log(channelToUsersMap);

        //for (const channelId in channelToUsersMap) {
        //    const userIds = channelToUsersMap[channelId];
        //    if (!Array.isArray(userIds) || userIds.length === 0) {
        //        msg.push(`Channel ID ${channelId} must have at least one user ID.`);
        //        // Swal.fire("Invalid Mapping", `Channel ID ${channelId} must have at least one user ID.`, "error");
        //        //  return;
        //    }
        //}

        // ✅ Append mapping to FormData
        formData.append("channelUserMap", JSON.stringify(channelToUsersMap));

        // 🔥 Send via Axios (or jQuery AJAX, if you prefer)
        if (msg.length > 0) {
            Swal.fire("Invalid Fields ", msg.join("\n"), "error");
        }
        else {
            axios.post("/Roster/TransferChannel", formData)
                .then(function (res) {
                    Swal.fire("Success", "Transfer completed successfully", "success");
                    $("#editChannelTransferModal").modal("hide");
                })
                .catch(function (err) {
                    console.error(err);
                    Swal.fire("Error", "Something went wrong", "error");
                });
        }
    });
    $('#editChannelModal').on('hidden.bs.modal', function () {
        // Your code here
        $("#channelQuickSearch").val("");

        $('.channel-item').each(function () {
            var label = $(this).text().toLowerCase();
            $(this).toggle(label.indexOf("") > -1);
        });

    });
    $(document).on("click", ".duty-cell",
        function () {

            const input = $("#monthYear").val();
            var isposted = $("#isposted").val().toLowerCase() === "false";

            if (!isposted) {
                Swal.fire({
                    title: "Roster Posted",
                    text: 'Roster Posted! cannot change Roster'
                });
            }
            if (isposted) {
                const cellText = $(this).text().trim();

                if (cellText === "D") {
                    $(this).text("R")
                        .removeClass("bg-success")
                        .addClass("bg-danger");
                } else {
                    $(this).text("D")
                        .removeClass("bg-danger")
                        .addClass("bg-success");
                }
            }
        }

    );

    $("#getChannel").click(function () {

        var user = $("#assignUser").val();
        console.log(user);
        axios.get("/Roster/GetUserAssignChannel", { params: { "UserId": user } }).then(
            function (res) {
                var assignmentDiv = $("#assignment");

                if (res.data.length == 0) {
                    assignmentDiv.html("No Channel Assigned to This User");
                }
                else {
                    let assignhtml = `<table class="table" ><thead class="thead-dark"><th>Channels Assigned</thead><tbody  style="max-height:200px;overflow-y:auto;display:block">`;
                    const channel = res.data?.toString().split(',').map(s => s.trim()).filter(Boolean);
                    const channelIds = channel.map(id => parseInt(id, 10));
                    const channelNames = channelIds
                        .map(id => {
                            const match = window.channels.find(ch => ch.id === id);
                            return match ? match.name : null;
                        })
                        .filter(Boolean);
                    channelNames.forEach((name => {
                        assignhtml += `<tr style="table-layout:fixed;display:table;width:100%" >
                        <td>${name}</td>

                        </tr>`;
                    }));
                    assignhtml += `</tbody></table>`;
                    assignmentDiv.html(assignhtml);


                }
                //let channeltr = $("#channelTable tr");
                //let channelTableBody = $("#channelTable");
                //channeltr.remove();




                //// Map IDs to names
                //// remove nulls if any ID didn't match

                //console.log(channelNames);

                //channelNames.forEach((v) => {
                //    let tr = document.createElement("tr");

                //    let td = document.createElement("td");
                //    td.textContent = v; // put channel name as text
                //    tr.appendChild(td);

                //    channelTableBody.append(tr); // jQuery append
                //});
            }


        );
    })

    document.getElementById("channelTransferSearch").addEventListener("keyup", function () {
        const filter = this.value.toLowerCase();
        const cards = document.querySelectorAll("#channelCards .col");
        console.log("it is working");

        cards.forEach(card => {
            const name = card.querySelector(".channel-name").textContent.toLowerCase();
            card.style.display = name.includes(filter) ? "" : "none";
        });
    });

    $("#getTransfer").click(function () {
        var userId = $("#transferBy").val();
        var transferTo = $("#transferTo").val();
        var rosterDate = $("#date").val();
        var transferReason = $("#transferReason").val();
        axios.get("/Roster/GetUserTransferChannel", { params: { "user": userId, "transferTo": transferTo, "rosterdate": rosterDate, "transferReason": transferReason } }).then(
            function (res) {
                let transferDiv = $("#transferChannels");

                // Clear old content
                transferDiv.empty();

                if (res.data.length === 0) {
                    transferDiv.html("<p>No transfers found.</p>");
                } else {
                    // Start table HTML
                    let tableHtml = `
            <table class="table table-bordered table-striped">
                <thead class="thead-dark">
                    <tr>
                        <th>Channels</th>
                        <th>Transferred By</th>
                        <th>Transferred To</th>
                        <th>Reason</th>
                        <th>Roster Date</th>
                    </tr>
                </thead>
                <tbody >
        `;

                    // Add each row from res.data
                    res.data.forEach(item => {
                        tableHtml += `
                <tr  >
                    <td>${item.channels}</td>
                    <td>${item.transferBy}</td>
                    <td>${item.transferTo}</td>
                    <td>${item.transferReason}</td>
                    <td>${item.rosterDate}</td>
                </tr>
            `;
                    });

                    // Close table
                    tableHtml += `
                </tbody>
            </table>
        `;

                    // Add table to div
                    transferDiv.html(tableHtml);
                    const dataTable2 = $('#transferTable').DataTable({
                        scrollY: '30vh',         // ✅ Enables vertical scrolling
                        scrollCollapse: true,
                        autoWidth: true,// ✅ Optional: collapses height if fewer rows
                        ordering: false,

                    });
                }

                console.log(res.data);
            }



        );
        //));
    });
});
