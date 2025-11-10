document.addEventListener('DOMContentLoaded', function () {
    // Add Caption Submit
    $('#addCaptionForm').on('submit', function (e) {
        e.preventDefault();

        const formData = {
            CaptionName: $('input[name="captionName"]', this).val(),
            IsActive: $('input[name="isActive"]', this).is(':checked'),
            BrandId: $('select[name="brandId"]', this).val(),
            CommercialTypeId: $('select[name="commercialTypeId"]', this).val()
        };

        axios.post('/Brand/AddCaption', formData)
            .then(function () {
                $('#addCaptionModal').modal('hide');
                Swal.fire('Success!', 'Caption added successfully.', 'success').then(() => location.reload());
            })
            .catch(function () {
                Swal.fire('Error!', 'Something went wrong.', 'error');
            });
    });

    // Edit Caption Submit
    $('#editCaptionForm').on('submit', function (e) {
        e.preventDefault();

        const id = $(this).data('caption-id');
        const formData = {
            Id: id,
            CaptionName: $('input[name="captionName"]', this).val(),
            IsActive: $('input[name="isActive"]', this).is(':checked'),
            BrandId: $('select[name="brandId"]', this).val(),
            CommercialTypeId: $('select[name="commercialTypeId"]', this).val()
        };

        axios.post('/Brand/UpdateCaption', formData)
            .then(function () {
                $('#editCaptionModal').modal('hide');
                Swal.fire('Success!', 'Caption updated successfully.', 'success').then(() => location.reload());
            })
            .catch(function () {
                Swal.fire('Error!', 'Something went wrong.', 'error');
            });
    });
});
