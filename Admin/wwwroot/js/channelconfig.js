document.addEventListener("DOMContentLoaded", function () {
    // Initialize DataTable
    $("#basic-datatables").DataTable({
        scrollY: '60vh',         // ✅ Enables vertical scrolling
        scrollCollapse: true,
        autoWidth: true,// ✅ Optional: collapses height if fewer rows
        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
});

    // Status filter
    document.getElementById("status-filter").addEventListener("change", function () {
        const selected = this.value;
        document.querySelectorAll("#basic-datatables tbody tr").forEach((row) => {
            const status = row.dataset.status;
            row.style.display = (selected === "all" || selected === status) ? "" : "none";
        });
    });

    // Edit channel modal
    document.addEventListener("click", function (e) {
        if (e.target.classList.contains("edit-channel-btn")) {
            const btn = e.target;
            const getData = (key) => btn.dataset[key];

            document.getElementById("id").value = getData("id");
            document.getElementById("name").value = getData("name");
            document.getElementById("recordingPath").value = getData("recordingpath");

            document.querySelector('select[name="workstationId"]').value = getData("workstation");
            document.querySelector('select[name="channelTypeId"]').value = getData("chananeltype");
            document.querySelector('select[name="channelFamilyId"]').value = getData("channelfamily");
            document.querySelector('select[name="channelNetworkId"]').value = getData("channelnetwork");
            const workstationSelect = document.querySelector('select[name="workstationId"]');
            workstationSelect.innerHTML = ""; // Clear existing options

            window.workstations.forEach(ws => {
                const option = document.createElement("option");
                option.value = ws.id;
                option.textContent = ws.name;
                workstationSelect.appendChild(option);
            });

            // Set selected workstation
            workstationSelect.value = getData("workstation");


            const check = (id, attr) => {
                document.getElementById(id).checked = btn.dataset[attr] === "true";
            };

            check("backup", "backup");
            check("feature", "feature");
            check("ftp", "ftp");
            check("production", "production");
            check("redundant", "redundant");
            check("featurearchive", "featurearchive");
            check("ml", "ml");
            check("active", "active");

            $("#editChannelModal").modal("show");
        }
    });

    // Edit Channel submit
    document.getElementById("editChannelForm").addEventListener("submit", function (e) {
        e.preventDefault();

        const formData = {
            Id: document.querySelector('#editChannelModal input[name="Id"]').value,
            Name: document.querySelector('#editChannelModal input[name="Name"]').value,
            RecordingPath: document.querySelector('#editChannelModal input[name="RecordingPath"]').value,
            workstationId: document.querySelector('#editChannelModal select[name="workstationId"]').value,
            channelTypeId: document.querySelector('#editChannelModal select[name="channelTypeId"]').value,
            channelFamilyId: document.querySelector('#editChannelModal select[name="channelFamilyId"]').value,
            channelNetworkId: document.querySelector('#editChannelModal select[name="channelNetworkId"]').value,

            isBackup: document.querySelector('#editChannelModal input[name="isBackup"]').checked,
            isFeatures: document.querySelector('#editChannelModal input[name="isFeatures"]').checked,
            isFTP: document.querySelector('#editChannelModal input[name="isFTP"]').checked,
            isProduction: document.querySelector('#editChannelModal input[name="isProduction"]').checked,
            isRedundant: document.querySelector('#editChannelModal input[name="isRedundant"]').checked,
            isFeatureArchive: document.querySelector('#editChannelModal input[name="isFeatureArchive"]').checked,
            isML: document.querySelector('#editChannelModal input[name="isML"]').checked,
            isActive: document.querySelector('#editChannelModal input[name="isActive"]').checked,
        };

        axios.post("/Channel/EditChannelConfig", formData)
            .then((response) => {
                $("#editChannelModal").modal("hide");
                Swal.fire("Success!", response.data.message, "success");
                location.reload();
            })
            .catch((error) => {
                const errors = error.response?.data?.errors || ["Something went wrong."];
                Swal.fire("Validation Error!", errors.join("<br>"), "error");
            });
    });

    // Add Channel modal
    document.getElementById("add-channel-btn").addEventListener("click", function () {
        $("#addChannelModal").modal("show");
    });

    // Add Channel submit
    document.getElementById("addChannelForm").addEventListener("submit", function (e) {
        e.preventDefault();

        const formData = {
            Name: document.querySelector('#addChannelModal input[name="Name"]').value,
            RecordingPath: document.querySelector('#addChannelModal input[name="RecordingPath"]').value,
            workstationId: document.querySelector('#addChannelModal select[name="WorkstationId"]').value,
            channelTypeId: document.querySelector('#addChannelModal select[name="ChannelTypeId"]').value,
            channelFamilyId: document.querySelector('#addChannelModal select[name="ChannelFamilyId"]').value,
            channelNetworkId: document.querySelector('#addChannelModal select[name="ChannelNetworkId"]').value,

            isBackup: document.querySelector('#addChannelModal input[name="isBackup"]').checked,
            isFeatures: document.querySelector('#addChannelModal input[name="isFeatures"]').checked,
            isFTP: document.querySelector('#addChannelModal input[name="isFTP"]').checked,
            isProduction: document.querySelector('#addChannelModal input[name="isProduction"]').checked,
            isRedundant: document.querySelector('#addChannelModal input[name="isRedundant"]').checked,
            isFeatureArchive: document.querySelector('#addChannelModal input[name="isFeatureArchive"]').checked,
            isML: document.querySelector('#addChannelModal input[name="isML"]').checked,
            isActive: document.querySelector('#addChannelModal input[name="isActive"]').checked,
        };

        axios.post("/Channel/AddChannelConfig", formData)
            .then((response) => {
                $("#addChannelModal").modal("hide");
                Swal.fire("Success!", response.data.message, "success");
                location.reload();
            })
            .catch((error) => {
                const errors = error.response?.data?.errors || ["Something went wrong."];
                Swal.fire("Error!", errors.join("<br>"), "error");
            });
    });
});
