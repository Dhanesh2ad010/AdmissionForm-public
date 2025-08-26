FilePond.registerPlugin(
    FilePondPluginImagePreview,
    FilePondPluginImageExifOrientation,
    FilePondPluginFileValidateSize,
    FilePondPluginImageEdit
);
FilePond.setOptions({

    storeAsFile: true,       // ✅ ensures file is submitted with form
    instantUpload: false     // ✅ disables async upload
});

// Select the file input and use 
// create() to turn it into a pond
const options = {
    labelIdle: 'Click or drag to upload (JPEG, PNG - Max 1MB)',
    maxFileSize: '1MB',
    acceptedFileTypes: ['image/jpeg', 'image/png'],
    styleLoadIndicatorPosition: 'center bottom',
    styleProgressIndicatorPosition: 'right bottom',
    styleButtonRemoveItemPosition: 'left bottom',
    styleButtonProcessItemPosition: 'right bottom'
};
FilePond.create(document.getElementById('profilePhotoInput'), options);
FilePond.create(document.getElementById('fatherPhotoInput'), options);
FilePond.create(document.getElementById('motherPhotoInput'), options);
FilePond.create(document.getElementById('signatureInput'), options);
