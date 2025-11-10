document.addEventListener('DOMContentLoaded', function () {
    $(document).on("click", "#add-caption-btn", function () {
        $('#addCaptionModal').modal('show');
        $('#ibrandSelect').select2({ dropdownParent: $('#addCaptionModal'), placeholder: 'Select a brand', width: '100%' });
        $('#icommercialSelect').select2({ dropdownParent: $('#addCaptionModal'), placeholder: 'Select a commercial type', width: '100%' });
    });

    $(document).on("click", ".edit-caption-btn", function () {
        const id = $(this).data("id");
        const name = $(this).data("name");
        const isActive = $(this).data("active") === true || $(this).data("active") === "true";
        const brand = $(this).data("brand");
        const commercialtype = $(this).data("commercialtype");

        $('#editCaptionForm input[name="captionName"]').val(name);
        $('#editCaptionForm input[name="isActive"]').prop('checked', isActive);
        $('#editCaptionForm').data('caption-id', id);
        $('#ebrandSelect').val(brand).trigger('change');
        $('#ecommercialSelect').val(commercialtype).trigger('change');

        $('#ebrandSelect').select2({ dropdownParent: $('#editCaptionModal'), placeholder: 'Select a brand', width: '100%' });
        $('#ecommercialSelect').select2({ dropdownParent: $('#editCaptionModal'), placeholder: 'Select a commercial type', width: '100%' });

        $('#editCaptionModal').modal('show');
    });
});
