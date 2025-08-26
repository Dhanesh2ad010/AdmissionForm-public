
 document.addEventListener("DOMContentLoaded", function(){
    // List of select IDs you want to make searchable
     const selectIds = [
         "#SchoolDetails_SchoolName6th",
         "#SchoolDetails_SchoolName7th",
         "#SchoolDetails_SchoolName8th",
         "#SchoolDetails_SchoolName9th",
         "#SchoolDetails_HSCDetails_SchoolName11th",
         "#SchoolDetails_SSLCDetails_SchoolName",
         "#SchoolDetails_HSCDetails_SchoolName12th"
     ];

    selectIds.forEach(id => {
        new TomSelect(id, {
            create: true,
            sortField: { field: "text", direction: "asc" },
            maxOptions: 50,
          
        });
    });
});

