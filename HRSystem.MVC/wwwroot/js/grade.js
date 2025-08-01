$(document).ready(function () {
  const table = $("#gradeTable").DataTable({
    responsive: true,
    autoWidth: false,
    dom:
      '<"row"<"col-sm-6"l><"col-sm-6"f>>' +
      '<"row"<"col-sm-12"tr>>' +
      '<"row"<"col-sm-5"i><"col-sm-7"p>>',

    ajax: {
      url: "/Grades/GetAll",
      dataSrc: function (json) {
        console.log("AJAX response:", json);

        // Handle null or unexpected response
        if (!json || !Array.isArray(json)) {
          console.warn("Invalid or null response received.");
          return []; // Return empty array to prevent DataTables error
        }
        return json;
      },
    },
    columns: [
      { data: "gradeID" },
      { data: "gradeName" },
      { data: "promotionCycle" },
      {
        data: "gradeID",

        render: function (data) {
          return `<button type="button" class="btn btn-sm btn-primary edit" data-id="${data}"><i class="fas fa-edit"></i></button>
                <button type="button" class="btn btn-sm btn-danger delete" data-id="${data}"><i class="fas fa-trash-alt"></i></button>`;
        },
      },
    ],
  });

    $(".btn-secondary[data-dismiss='modal']").click(function () {
    // Clear error indicators
    resetFormErrors("#gradeForm");
  });

  function resetFormErrors(formSelector) {
    const form = document.querySelector(formSelector);

    if (!form) return;

    // Reset aria-invalid attributes on inputs and selects
    const elementsToReset = form.querySelectorAll("input, select, textarea");
    elementsToReset.forEach((el) => {
      el.setAttribute("aria-invalid", "false");
      el.classList.remove("error"); // remove error class if applied
    });

    // Hide error labels
    const errorLabels = form.querySelectorAll("label.error");
    errorLabels.forEach((label) => {
      label.style.display = "none";
    });
  }

  $("#btnAdd").click(function () {
     debugger;
    // Clear error indicators
    resetFormErrors("#gradeForm");
    $("#gradeForm")[0].reset();
    $("#GradeID").val("");
    $("#GradeName").val("");
    $("#gradeModalLabel").text("Add Grade");
    $('#gradeForm button[type="submit"]').text("Save");
    $("#gradeModal").modal("show");
  });

  $("#gradeTable").on("click", ".edit", function () {
    debugger;
    // Clear error indicators
    resetFormErrors("#gradeForm");
    $('#gradeForm button[type="submit"]').text("Update");
    const id = $(this).data("id");
    $.get(`/Grades/Get/${id}`, function (data) {
      $("#GradeID").val(data.gradeID);
      $("#GradeName").val(data.gradeName);
      $("#PromotionCycle").val(data.promotionCycle);
      $("#gradeModalLabel").text("Edit Grade");
      $("#gradeModal").modal("show");
    });
  });

  $("#gradeForm").validate({
    rules: {
      GradeName: "required",
      PromotionCycle: "required",
    },
    messages: {
      GradeName: "Please enter the grade",
      PromotionCycle: "Please fill promotion cycle details",
    },
  });

  $("#gradeForm").submit(function (e) {
    e.preventDefault();
    if (!$(this).valid()) {
      return; // Stop if form is invalid
    }
    const gradeID = $("#GradeID").val().trim();
    const isEdit = gradeID !== "";
    // Build the grade object
    const grade = {
      GradeName: $("#GradeName").val().trim(),
      PromotionCycle: $("#PromotionCycle").val(),
    };

    // Only include GradeID if editing
    if (isEdit) {
      grade.gradeID = parseInt(gradeID);
    }

    const method = isEdit ? "PUT" : "POST";
    const url = isEdit ? `/Grades/Update/${gradeID}` : "/Grades/Create";

    console.log("Payload:", JSON.stringify(grade));

    $.ajax({
      url: url,
      method: method,
      contentType: "application/json; charset=utf-8",
      data: JSON.stringify(grade),
      success: function (response) {
        debugger;
        console.log("Server response:", response);
        $("#gradeModal").modal("hide");
        table.ajax.reload();
      },
      error: function (xhr) {
        console.error("Error:", xhr.status, xhr.responseText);
        alert("Failed to save grade. Check console for details.");
      },
    });
  });

  //   $("#employeeTable").on("click", ".delete", function () {
  //     debugger;
  //     const id = $(this).data("id");
  //     if (confirm("Are you sure you want to delete this employee?")) {
  //       $.ajax({
  //         url: `/Employees/Delete/${id}`,
  //         method: "DELETE",
  //         success: function () {
  //           table.ajax.reload();
  //         },
  //       });
  //     }
  //   });

  $("#gradeTable").on("click", ".delete", function () {
    const id = $(this).data("id");

    Swal.fire({
      title: "Are you sure?",
      text: "You won't be able to revert this!",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#3085d6",
      cancelButtonColor: "#d33",
      confirmButtonText: "Yes, delete it!",
    }).then((result) => {
      if (result.isConfirmed) {
        $.ajax({
          url: `/Grades/Delete/${id}`,
          method: "DELETE",
          success: function () {
            Swal.fire("Deleted!", "The grade has been deleted.", "success");
            // Reload the DataTable
            $("#gradeTable").DataTable().ajax.reload();
          },
          error: function () {
            Swal.fire(
              "Error!",
              "There was a problem deleting the grade.",
              "error"
            );
          },
        });
      }
    });
  });
});
