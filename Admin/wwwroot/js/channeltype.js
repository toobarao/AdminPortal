document.addEventListener("DOMContentLoaded", function () {
    // Initialize DataTable
    $("#basic-datatables").DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows

        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
});

    // Status Filter
    document.getElementById("status-filter").addEventListener("change", function () {
        const selected = this.value;
        const rows = document.querySelectorAll("#basic-datatables tbody tr");

        rows.forEach((row) => {
            const status = row.getAttribute("data-status");
            if (selected === "all" || selected === status) {
                row.style.display = "";
            } else {
                row.style.display = "none";
            }
        });
    });

    // Edit Channel Type
    document.addEventListener("click", function (e) {
        if (e.target.classList.contains("edit-channelType-btn")) {
            const btn = e.target;
            const id = btn.getAttribute("data-id");
            const name = btn.getAttribute("data-name");
            const isActive = btn.getAttribute("data-active") === "true";

            Swal.fire({
                title: "Edit Channel Type",
                html: `
                    <div>
                        <div style="display: flex; align-items: center; gap: 10px;">
                            <label for="Id" style="min-width: 100px; margin: 0;">Channel Type Id</label>
                            <input id="Id" class="swal2-input" value="${id}" readonly style="flex: 1; margin: 0;">
                        </div><br/>
                        <div style="display: flex; align-items: center; gap: 10px;">
                            <label for="nameInput" style="min-width: 100px; margin: 0;">Channel Type Name</label>
                            <input id="nameInput" class="swal2-input" value="${name}" placeholder="Enter channel type name" style="flex: 1; margin: 0; font-size:1rem">
                        </div><br/>
                        <div>
                            <input type="checkbox" id="active" ${isActive ? "checked" : ""} style="width: 18px; height: 18px;">
                            <label for="active" style="margin: 0;">Active</label>
                        </div>
                    </div>
                `,
                showCancelButton: true,
                confirmButtonText: "Update",
                cancelButtonText: "Cancel",
                preConfirm: () => {
                    const updatedName = document.getElementById("nameInput").value.trim();
                    const updatedActive = document.getElementById("active").checked;

                    if (!updatedName) {
                        Swal.showValidationMessage("Please enter a channel type name");
                        return false;
                    }

                    return { id, name: updatedName, isActive: updatedActive };
                }
            }).then((result) => {
                if (result.isConfirmed) {
                    const { id, name, isActive } = result.value;

                    axios.post("/Channel/EditchannelType", { id, name, isActive })
                        .then(() => {
                            Swal.fire("Success!", "Channel type updated successfully.", "success");
                        })
                        .catch(handleAxiosError);
                }
            });
        }
    });

    // Add Channel Type
    document.getElementById("add-channelType-btn").addEventListener("click", function () {
        Swal.fire({
            title: "Add Channel Type",
            html: `
                <div>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <label for="addName" style="min-width: 100px; margin: 0;">Channel Type Name</label>
                        <input id="addName" class="swal2-input" placeholder="Enter channel type name" name="Name" style="flex: 1; margin: 0;">
                    </div><br/>
                    <div>
                        <input type="checkbox" id="addActive" name="isActive" style="width: 18px; height: 18px;">
                        <label for="active" style="margin: 0;">Active</label>
                    </div>
                </div>
            `,
            showCancelButton: true,
            confirmButtonText: "Insert",
            cancelButtonText: "Cancel",
            preConfirm: () => {
                const updatedName = document.getElementById("addName").value.trim();
                const updatedActive = document.getElementById("addActive").checked;

                if (!updatedName) {
                    Swal.showValidationMessage("Please enter a channel type name");
                    return false;
                }

                return { name: updatedName, isActive: updatedActive };
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const { name, isActive } = result.value;

                axios.post("/Channel/AddchannelType", { name, isActive })
                    .then(() => {
                        Swal.fire("Success!", "Channel type added successfully.", "success");
                    })
                    .catch(handleAxiosError);
            }
        });
    });

    // Axios error handler
    function handleAxiosError(error) {
        if (error.response && error.response.status === 400 && error.response.data.errors) {
            const errors = error.response.data.errors;
            let errorMessages = "";
            for (const key in errors) {
                if (errors.hasOwnProperty(key)) {
                    errorMessages += errors[key].join("<br>") + "<br>";
                }
            }
            Swal.fire("Validation Error", errorMessages, "error");
        } else {
            Swal.fire("Error!", "Something went wrong.", "error");
        }
    }
});
