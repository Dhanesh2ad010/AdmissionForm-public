


document.getElementById("PersonalDetails_DateOfBirth").addEventListener("change", function () {
    const dob = new Date(this.value);
    const today = new Date();

    let age = today.getFullYear() - dob.getFullYear();
    const m = today.getMonth() - dob.getMonth();

    if (m < 0 || (m === 0 && today.getDate() < dob.getDate())) {
        age--;
    }

    document.getElementById("PersonalDetails_Age").value = age >= 0 ? age : '';
});


document.addEventListener('DOMContentLoaded', function () {

    // Tenth Standard Marks Calculation
    const subjectFields = [
        'Language',
        'English',
        'Mathematics',
        'Science',
        'SocialScience',
        'OtherSubject'
    ];

    console.log("Script triggered...");

    function calculateTotals() {
        let totalMarks = 0;
        let obtainedMarks = 0;

        subjectFields.forEach(subject => {
            const totalField = document.getElementById(`SchoolDetails_SSLCDetails_${subject}Marks`);
            const obtainedField = document.getElementById(`SchoolDetails_SSLCDetails_${subject}ObtainedMarks`);

      

            // Only calculate if both have values
            if (totalField && obtainedField && totalField.value && obtainedField.value) {
                totalMarks += parseFloat(totalField.value) || 0;
                obtainedMarks += parseFloat(obtainedField.value) || 0;
            }
        });

        // Update the total fields
        const totalMarkField = document.getElementById('SchoolDetails_SSLCDetails_TotalMarks');
        const obtainedMarkField = document.getElementById('SchoolDetails_SSLCDetails_ObtainedMarks');

        if (totalMarkField) {
            totalMarkField.value = totalMarks;
            
        }
        if (obtainedMarkField) {
            obtainedMarkField.value = obtainedMarks;
            
        }
    }

    // Add event listeners to all subject mark fields
    subjectFields.forEach(subject => {
        const totalField = document.getElementById(`SchoolDetails_SSLCDetails_${subject}Marks`);
        const obtainedField = document.getElementById(`SchoolDetails_SSLCDetails_${subject}ObtainedMarks`);

        if (totalField) {
          
            totalField.addEventListener('input', calculateTotals);
        }
        if (obtainedField) {
            
            obtainedField.addEventListener('input', calculateTotals);
        }
    });

    // Calculate on initial load
    calculateTotals();

});
document.addEventListener("DOMContentLoaded", function () {

    function getNumber(id) {
        const input = document.getElementById(id);
        if (!input) {
            console.warn("Missing field:", id);
            return 0;
        }
        const val = input.value.trim();
        return parseFloat(val) || 0;
    }

    function setField(id, value) {
        const field = document.getElementById(id);
        if (!field) {
            console.warn("Missing output field:", id);
            return;
        }
        field.value = value.toFixed(2);
    }

    function hscacaSum() {
        const math = getNumber("SchoolDetails_HSCDetails_TwelfthStdAcaMathematicsMark");
        const phy = getNumber("SchoolDetails_HSCDetails_TwelfthStdAcaPhysicsMark");
        const chem = getNumber("SchoolDetails_HSCDetails_TwelfthStdAcaChemistryMark");
        const lang = getNumber("SchoolDetails_HSCDetails_TwelfthStdAcaLanguageMark");
        const eng = getNumber("SchoolDetails_HSCDetails_TwelfthStdAcaEnglishMark");
        const elec = getNumber("SchoolDetails_HSCDetails_TwelfthStdAcaElectiveMark");

        const total = lang + eng + math + phy + chem + elec;
        const cutoff = math + ((phy + chem) / 2);
        const pcm = (math + phy + chem) / 3;

        setField("SchoolDetails_HSCDetails_TwelfthStdAcaTotalMarks", total);
        setField("SchoolDetails_HSCDetails_TwelfthStdAcaCutOffMark", cutoff);
        setField("SchoolDetails_HSCDetails_TwelfthStdAcaPCMAverage", pcm);
    }

    function hscvocSum() {
        const chem = getNumber("SchoolDetails_HSCDetails_TwelfthStdVocChemistryMark");
        const math_phy = getNumber("SchoolDetails_HSCDetails_TwelfthStdVocMathematicsOrPhysicsMark");
        const theory = getNumber("SchoolDetails_HSCDetails_TwelfthStdVocVocationalTheoryMark");
        const prac = getNumber("SchoolDetails_HSCDetails_TwelfthStdVocPracticalMark");
        const lang = getNumber("SchoolDetails_HSCDetails_TwelfthStdVocLanguageMark");
        const eng = getNumber("SchoolDetails_HSCDetails_TwelfthStdVocEnglishMark");

        const total = chem + math_phy + theory + prac + lang + eng;
        const cutoff = chem + ((math_phy + theory) / 2);
        const pcm = (chem + math_phy + theory) / 3;

        setField("SchoolDetails_HSCDetails_TwelfthStdVocTotalMarks", total);
        setField("SchoolDetails_HSCDetails_TwelfthStdVocCutOffMark", cutoff);
        setField("SchoolDetails_HSCDetails_TwelfthStdVocPCMAverage", pcm);
    }

    const acaFields = [
        "SchoolDetails_HSCDetails_TwelfthStdAcaLanguageMark",
        "SchoolDetails_HSCDetails_TwelfthStdAcaEnglishMark",
        "SchoolDetails_HSCDetails_TwelfthStdAcaMathematicsMark",
        "SchoolDetails_HSCDetails_TwelfthStdAcaPhysicsMark",
        "SchoolDetails_HSCDetails_TwelfthStdAcaChemistryMark",
        "SchoolDetails_HSCDetails_TwelfthStdAcaElectiveMark"
    ];

    const vocFields = [
        "SchoolDetails_HSCDetails_TwelfthStdVocLanguageMark",
        "SchoolDetails_HSCDetails_TwelfthStdVocEnglishMark",
        "SchoolDetails_HSCDetails_TwelfthStdVocChemistryMark",
        "SchoolDetails_HSCDetails_TwelfthStdVocMathematicsOrPhysicsMark",
        "SchoolDetails_HSCDetails_TwelfthStdVocVocationalTheoryMark",
        "SchoolDetails_HSCDetails_TwelfthStdVocPracticalMark"
    ];

    function bindListeners() {
        acaFields.forEach(id => {
            const el = document.getElementById(id);
            if (el) el.addEventListener("input", hscacaSum);
        });

        vocFields.forEach(id => {
            const el = document.getElementById(id);
            if (el) el.addEventListener("input", hscvocSum);
        });

        // Initial calculation
        hscacaSum();
        hscvocSum();
    }

    // If you are using tabs
    const hscTabTrigger = document.querySelector('[data-bs-target="#hsc"]');
    if (hscTabTrigger) {
        hscTabTrigger.addEventListener("shown.bs.tab", () => {
            bindListeners();
        });

        const hscPane = document.querySelector("#hsc");
        if (hscPane?.classList.contains("show") && hscPane.classList.contains("active")) {
            bindListeners();
        }
    } else {
        // If no tabs, bind immediately
        bindListeners();
    }
});
function populateYearDropdowns(ids, startYear) {
    let currentYear = new Date().getFullYear();

    ids.forEach(dropdownId => {
        let select = document.getElementById(dropdownId);

        // Clear old options if function is called again
        select.innerHTML = "";
        let defaultOption = document.createElement("option");
        defaultOption.value = "";
        defaultOption.text = "Select Year";
        defaultOption.disabled = true;
        defaultOption.selected = true;
        select.appendChild(defaultOption);
        for (let year = currentYear; year >= startYear; year--) {
            let option = document.createElement("option");
            option.value = year;
            option.text = year;
            select.appendChild(option);
        }
    });
}

// ✅ Example usage: pass a list of IDs
populateYearDropdowns(["SchoolDetails_PassingYear6th",
    "SchoolDetails_PassingYear7th",
    "SchoolDetails_PassingYear8th",
    "SchoolDetails_PassingYear9th",
    "SchoolDetails_SSLCDetails_PassingYear",
    "SchoolDetails_HSCDetails_PassingYear11th",
    "SchoolDetails_HSCDetails_PassingYear12th"], 1990);


function copySchoolDetails() {
    var checkbox = document.getElementById("sameForAllSchools");

    // Get 6th standard selectors
    let schoolName6 = document.querySelector('[name="SchoolDetails.SchoolName6th"]');
    let schoolType6 = document.querySelector('[name="SchoolDetails.SchoolType6th"]');
    let schoolCategory6 = document.querySelector('[name="SchoolDetails.SchoolCategory6th"]');
    let schoolMedium6 = document.querySelector('[name="SchoolDetails.SchoolMedium6th"]');
    let passingYear6 = document.querySelector('[name="SchoolDetails.PassingYear6th"]');

    if (checkbox.checked) {
        // Capture base values
        let nameVal = schoolName6.value;
        let typeVal = schoolType6.value;
        let catVal = schoolCategory6.value;
        let medVal = schoolMedium6.value;
        let passVal = parseInt(passingYear6.value) || 0;

        // Grades list
        let gradeFields = [
            { name: "SchoolDetails.SchoolName7th", type: "SchoolDetails.SchoolType7th", cat: "SchoolDetails.SchoolCategory7th", med: "SchoolDetails.SchoolMedium7th", pass: "SchoolDetails.PassingYear7th", diff: 1 },
            { name: "SchoolDetails.SchoolName8th", type: "SchoolDetails.SchoolType8th", cat: "SchoolDetails.SchoolCategory8th", med: "SchoolDetails.SchoolMedium8th", pass: "SchoolDetails.PassingYear8th", diff: 2 },
            { name: "SchoolDetails.SchoolName9th", type: "SchoolDetails.SchoolType9th", cat: "SchoolDetails.SchoolCategory9th", med: "SchoolDetails.SchoolMedium9th", pass: "SchoolDetails.PassingYear9th", diff: 3 },
            { name: "SchoolDetails.SSLCDetails.SchoolName", type: "SchoolDetails.SSLCDetails.SchoolType", cat: "SchoolDetails.SSLCDetails.SchoolCategory", med: "SchoolDetails.SSLCDetails.SchoolMedium", pass: "SchoolDetails.SSLCDetails.PassingYear", diff: 4 },
            { name: "SchoolDetails.HSCDetails.SchoolName11th", type: "SchoolDetails.HSCDetails.SchoolType11th", cat: "SchoolDetails.HSCDetails.SchoolCategory11th", med: "SchoolDetails.HSCDetails.SchoolMedium11th", pass: "SchoolDetails.HSCDetails.PassingYear11th", diff: 5 },
            { name: "SchoolDetails.HSCDetails.SchoolName12th", type: "SchoolDetails.HSCDetails.SchoolType12th", cat: "SchoolDetails.HSCDetails.SchoolCategory12th", med: "SchoolDetails.HSCDetails.SchoolMedium12th", pass: "SchoolDetails.HSCDetails.PassingYear12th", diff: 6 },
        ];

        // Loop through and assign values
        gradeFields.forEach(g => {
            let n = document.querySelector(`[name="${g.name}"]`);
            let t = document.querySelector(`[name="${g.type}"]`);
            let c = document.querySelector(`[name="${g.cat}"]`);
            let m = document.querySelector(`[name="${g.med}"]`);
            let p = document.querySelector(`[name="${g.pass}"]`);

            // For Tom-Select elements, use the Tom-Select instance to set values
            if (n) {
                // Check if it's a Tom-Select element
                if (n.tomselect) {
                    n.tomselect.setValue(nameVal, true);
                } else {
                    n.value = nameVal;
                }
            }

            if (t) t.value = typeVal;
            if (c) c.value = catVal;
            if (m) m.value = medVal;
            if (p && passVal) p.value = (passVal + g.diff).toString();
        });
    } else {
        let gradeFields = [
            { name: "SchoolDetails.SchoolName7th", type: "SchoolDetails.SchoolType7th", cat: "SchoolDetails.SchoolCategory7th", med: "SchoolDetails.SchoolMedium7th", pass: "SchoolDetails.PassingYear7th" },
            { name: "SchoolDetails.SchoolName8th", type: "SchoolDetails.SchoolType8th", cat: "SchoolDetails.SchoolCategory8th", med: "SchoolDetails.SchoolMedium8th", pass: "SchoolDetails.PassingYear8th" },
            { name: "SchoolDetails.SchoolName9th", type: "SchoolDetails.SchoolType9th", cat: "SchoolDetails.SchoolCategory9th", med: "SchoolDetails.SchoolMedium9th", pass: "SchoolDetails.PassingYear9th" },
            { name: "SchoolDetails.SSLCDetails.SchoolName", type: "SchoolDetails.SSLCDetails.SchoolType", cat: "SchoolDetails.SSLCDetails.SchoolCategory", med: "SchoolDetails.SSLCDetails.SchoolMedium", pass: "SchoolDetails.SSLCDetails.PassingYear" },
            { name: "SchoolDetails.HSCDetails.SchoolName11th", type: "SchoolDetails.HSCDetails.SchoolType11th", cat: "SchoolDetails.HSCDetails.SchoolCategory11th", med: "SchoolDetails.HSCDetails.SchoolMedium11th", pass: "SchoolDetails.HSCDetails.PassingYear11th" },
            { name: "SchoolDetails.HSCDetails.SchoolName12th", type: "SchoolDetails.HSCDetails.SchoolType12th", cat: "SchoolDetails.HSCDetails.SchoolCategory12th", med: "SchoolDetails.HSCDetails.SchoolMedium12th", pass: "SchoolDetails.HSCDetails.PassingYear12th" },
        ];

        // Loop through and clear values
        gradeFields.forEach(g => {
            let n = document.querySelector(`[name="${g.name}"]`);
            let t = document.querySelector(`[name="${g.type}"]`);
            let c = document.querySelector(`[name="${g.cat}"]`);
            let m = document.querySelector(`[name="${g.med}"]`);
            let p = document.querySelector(`[name="${g.pass}"]`);

            // Clear Tom-Select elements
            if (n) {
                if (n.tomselect) {
                    n.tomselect.clear(true);
                } else {
                    n.value = "";
                }
            }

            if (t) t.value = "";
            if (c) c.value = "";
            if (m) m.value = "";
            if (p) p.value = "";
        });
    
    }
}
