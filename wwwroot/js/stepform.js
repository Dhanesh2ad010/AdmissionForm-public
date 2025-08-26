


// Your submit logic
function onSubmit() {
    // Replace with your actual form submission logic
    document.getElementById('admissionform').submit();
}

$('#smartwizard').smartWizard({

    selected: 0, // Initial selected step, 0 = first step
    theme: 'round', // theme for the wizard, related css need to include for other than default theme
    justified: true, // Nav menu justification. true/false
    autoAdjustHeight: true, // Automatically adjust content height
    backButtonSupport: true, // Enable the back button support
    enableUrlHash: true, // Enable selection of the step based on url hash
    transition: {
        animation: 'slideSwing', // Animation effect on navigation, none|fade|slideHorizontal|slideVertical|slideSwing|css(Animation CSS class also need to specify)
        speed: '400', // Animation speed. Not used if animation is 'css'
        easing: '', // Animation easing. Not supported without a jQuery easing plugin. Not used if animation is 'css'
        prefixCss: '', // Only used if animation is 'css'. Animation CSS prefix
        fwdShowCss: '', // Only used if animation is 'css'. Step show Animation CSS on forward direction
        fwdHideCss: '', // Only used if animation is 'css'. Step hide Animation CSS on forward direction
        bckShowCss: '', // Only used if animation is 'css'. Step show Animation CSS on backward direction
        bckHideCss: '', // Only used if animation is 'css'. Step hide Animation CSS on backward direction
    },

    toolbar: {
        position: 'bottom', // none|top|bottom|both
        showNextButton: true, // show/hide a Next button
        showPreviousButton: true, // show/hide a Previous button
        extraHtml: '<button id="btnSubmit" class="btn btn-success" onclick="onSubmit()" style="display:none;">Submit</button>', // Extra html to show on toolbar
       
    },
    anchorSettings: {
        enableAllAnchors: false, // Only allow sequential navigation
        markDoneStep: true,
        markAllPreviousStepsAsDone: true,
    },
    anchor: {
        enableNavigation: true, // Enable/Disable anchor navigation
        enableNavigationAlways: false, // Activates all anchors clickable always
        enableDoneState: true, // Add done state on visited steps
        markPreviousStepsAsDone: true, // When a step selected by url hash, all previous steps are marked done
        unDoneOnBackNavigation: false, // While navigate back, done state will be cleared
        enableDoneStateNavigation: true // Enable/Disable the done state navigation
    },
    keyboard: {
        keyNavigation: true, // Enable/Disable keyboard navigation(left and right keys are used if enabled)
        keyLeft: [37], // Left key code
        keyRight: [39] // Right key code
    },
    lang: { // Language variables for button
        next: 'Next',
        previous: 'Previous'
    },

    disabledSteps: [], // Array Steps disabled
    errorSteps: [], // Array Steps error
    warningSteps: [], // Array Steps warning
    hiddenSteps: [], // Hidden steps
    getContent: null // Callback function for content loading
});




$(document).ready(function () {
    $('#sameAsPermanent').on('change', function () {
        const isChecked = $(this).is(':checked');

        // Text inputs
        $('#PersonalDetails_CommunicationAddressNo').val(isChecked ? $('#PersonalDetails_PermanentAddressNo').val() : '');
        $('#PersonalDetails_CommunicationAddressStreet').val(isChecked ? $('#PersonalDetails_PermanentAddressStreet').val() : '');
        $('#PersonalDetails_CommunicationAddressLocation').val(isChecked ? $('#PersonalDetails_PermanentAddressLocation').val() : '');
        $('#PersonalDetails_CommunicationAddressPincode').val(isChecked ? $('#PersonalDetails_PermanentAddressPincode').val() : '');

        // Select dropdowns (use .val() and .trigger('change') if needed)
        $('#PersonalDetails_CommunicationAddressTaluk').val(isChecked ? $('#PersonalDetails_PermanentAddressTaluk').val() : '').trigger('change');
        $('#PersonalDetails_CommunicationAddressDistrict').val(isChecked ? $('#PersonalDetails_PermanentAddressDistrict').val() : '').trigger('change');
        $('#PersonalDetails_CommunicationAddressState').val(isChecked ? $('#PersonalDetails_PermanentAddressState').val() : '').trigger('change');
    });
    $('#smartwizard').on("leaveStep", function (e, anchorObject, stepNumber, nextStepNumber, stepDirection) {

        
        if (stepDirection === 'forward') {
            let isValid = true;

            // Client-side validation
            $('#step-' + (stepNumber + 1)).find("input[required]").each(function () {
                if (!$(this).val()) {
                    isValid = false;
                    $(this).addClass("is-invalid");
                } else {
                    $(this).removeClass("is-invalid");
                }
            });

            if (!isValid) {
                $("#smartwizard").smartWizard("setState", [stepNumber], "error");
                
            } else {
                $("#smartwizard").smartWizard("unsetState", [stepNumber], "error");
            }

        

            // Call server-side validation/save
            switch (stepNumber) {
                case 0:
                    saveStep('/Admission/Create?handler=Step1', stepNumber, nextStepNumber);
                    break;
                case 1:
                    saveStep('/Admission/Create?handler=Step2', stepNumber, nextStepNumber);
                    break;
                case 3:
                    saveStep('/Admission/Create?handler=Step3', stepNumber, nextStepNumber);
                    break;
                case 4:
                    saveStep('/Admission/Create?handler=Step4', stepNumber, nextStepNumber);
                    break;
             
            }

            
        }
    });

    function saveStep(url, stepNumber, nextStepNumber) {
        const formData = new FormData(document.querySelector('form'));
        fetch(url, {
            method: 'POST',
            body: formData
        })
            .then(res => res.json())
            .then(data => {
                // Clear previous errors
                document.querySelectorAll("[data-valmsg-for]").forEach(el => el.textContent = "");
                const summary = document.querySelector("#validation-summary");
                if (summary) summary.textContent = "";

                if (!data.success) {
                    $("#smartwizard").smartWizard("setState", [stepNumber], "error");

                    if (data.errors) {
                        data.errors.forEach(err => {
                            const key = err.key || err.Key;   // ASP.NET serializes to camelCase by default
                            if (!key) {
                                // model-level error (not tied to field)
                                if (summary) summary.textContent = err.errors[0];
                                return;
                            }

                            // Find span that matches data-valmsg-for="..."
                            const errorSpan = document.querySelector(`[data-valmsg-for='${key}']`);
                            if (errorSpan) {
                                errorSpan.textContent = err.errors[0]; // show first error
                                errorSpan.classList.add("text-danger");
                            }
                        });
                    }
                } else {
                    $("#smartwizard").smartWizard("unsetState", [stepNumber], "error");
                    $("#smartwizard").smartWizard("goToStep", nextStepNumber);
                }
            })
            .catch(err => {
                alert("Something went wrong. Please try again.");
                console.error(err);
            });
    }

    $('#smartwizard').on("showStep", function (e, anchorObject, stepIndex, stepDirection) {
        var stepInfo = $('#smartwizard').smartWizard("getStepInfo");
        if (stepIndex === stepInfo.totalSteps - 1) {
            $('#btnSubmit').show();     // show on last step
        } else {
            $('#btnSubmit').hide();     // hide on other steps
        }
    });
    const academicFieldIds = ["academic"];
    const vocationalFieldIds = ["vocational"];
    const markSelect = document.getElementById("SchoolDetails_HSCDetails_EducationQualification12th");

    // ✅ Function to update visibility
    function updateVisibility(value) {
        // Hide all first
        [...academicFieldIds, ...vocationalFieldIds].forEach(id => {
            document.getElementById(id).style.display = "none";
        });

        if (value === "HSC(Academic)") {
            academicFieldIds.forEach(id => document.getElementById(id).style.display = "block");
        }
        else if (value === "HSC(Vocational)") {
            vocationalFieldIds.forEach(id => document.getElementById(id).style.display = "block");
        }
        else if (value) {
            alert("❌ Error loading section. Please select Academic or Vocational.");
        }
       
        $('#smartwizard').smartWizard("fixHeight");
    }

    // ✅ Run on page load
    updateVisibility(markSelect.value);

    // ✅ Run on change
    markSelect.addEventListener("change", function () {
        updateVisibility(this.value);
    });

    const gqFieldIds = [
        "AllottedCommunity",
        "AdmittedCategory",
        "Round",
        "CounsellingApplicationNoid",
        "GQAdmissionNumberid",
        "CounsellingGeneralRankid",
        "FirstGraduateCertificateNoid",
    ];
    const quotaSelect = document.getElementById("AdmissionRecords_Quota");

    function toggleGQFields() {
        let show = quotaSelect.value === "GOVERNMENT QUOTA";
        gqFieldIds.forEach(id => {
            document.getElementById(id).style.display = show ? "block" : "none";
        });
        $('#smartwizard').smartWizard("fixHeight");
    }

    // ✅ Run once on page load
    toggleGQFields();
    // ✅ Run on change
    quotaSelect.addEventListener("change", toggleGQFields);


    // ---------------- Later Fields ----------------
    const laterFieldIds = ["Qualification", "Diplomacol"];
    const admissionforSelect = document.getElementById("AdmissionRecords_AdmissionFor");

    function toggleLaterFields() {
        let show = admissionforSelect.value === "Direct II Year";
        laterFieldIds.forEach(id => {
            document.getElementById(id).style.display = show ? "block" : "none";
        });
        $('#smartwizard').smartWizard("fixHeight");
    }

    // ✅ Run once on page load
    toggleLaterFields();
    // ✅ Run on change
    admissionforSelect.addEventListener("change", toggleLaterFields);


    // ---------------- Qualification Fields ----------------
    const hscthFieldIds = ["hscid"];
    const diplomafieldIds = ["diplomasem2", "diplomasem1"];
    const qualificationSelect = document.getElementById("SchoolDetails_Qualification");

    function toggleQualificationFields() {
        // Show HSC field if qualification is "Diploma Lateral Entry" or "None"
        let showHsc = qualificationSelect.value === "Diploma Lateral Entry" || qualificationSelect.value === "None";
        hscthFieldIds.forEach(id => {
            document.getElementById(id).style.display = showHsc ? "block" : "none";
        });

        // Show Diploma fields only if qualification is "Diploma Regular"
        let showDiploma = qualificationSelect.value === "Diploma Regular";
        diplomafieldIds.forEach(id => {
            document.getElementById(id).style.display = showDiploma ? "block" : "none";
        });

        $('#smartwizard').smartWizard("fixHeight");
    }

    // ✅ Run once on page load
    toggleQualificationFields();
    // ✅ Run on change
    qualificationSelect.addEventListener("change", toggleQualificationFields);

    const modeFieldIds = ["BusRoute", "BusStop", "BusNo", "BusTime"];
    const modeSelect = document.getElementById("AdmissionRecords_Mode");

    function toggleModeFields() {
        let show = modeSelect.value === "Transport";
        modeFieldIds.forEach(id => {
            document.getElementById(id).style.display = show ? "block" : "none";
        });
        $('#smartwizard').smartWizard("fixHeight");
    }

    // ✅ Run on page load (initial state)
    toggleModeFields();

    // ✅ Run on dropdown change
    modeSelect.addEventListener("change", toggleModeFields);

});



