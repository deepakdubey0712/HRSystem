$(document).ready(function () {
  const table = $("#salarycomponentTable").DataTable({
    responsive: true,
    autoWidth: false,
    dom:
      '<"row"<"col-sm-6"l><"col-sm-6"f>>' +
      '<"row"<"col-sm-12"tr>>' +
      '<"row"<"col-sm-5"i><"col-sm-7"p>>',

    ajax: {
      url: "/SalaryComponents/GetAll",
      type: "GET",
      dataType: "json",
      dataSrc: function (json) {
        console.log("AJAX response:", json);
        // Ensure the response has a 'data' property or return the array directly
        return json.data || json;
      },
      error: function (xhr, error, thrown) {
        console.error("DataTable AJAX error:", error, thrown);
      },
    },

    columns: [
      { data: "componentID" },
      { data: "componentName" },
      { data: "componentType" },
      {
        data: "isTaxable",
        render: function (data) {
          return data ? "true" : "false";
        },
      },
      {
        data: "componentID",
        render: function (data) {
          return `
           <div class="d-flex gap-2 flex-wrap">
            <button class="btn btn-sm btn-primary edit" data-id="${data}"><i class="fas fa-edit"></i></button>
            <button class="btn btn-sm btn-danger delete" data-id="${data}"><i class="fas fa-trash"></i></button>
           </div>`;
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
    resetFormErrors("#salaryForm");
    $("#salaryModal").modal("show");
    $("#salaryForm")[0].reset();
    $("#componentID").val("");
    $("#salaryModalLabel").text("Add Salary Component");
    $('#salaryForm button[type="submit"]').text("Save");
    $("#salaryModal").modal("show");
  });

  $("#salarycomponentTable").on("click", ".edit", function () {
    debugger;
    // Clear error indicators
    resetFormErrors("#salaryForm");
    $('#salaryForm button[type="submit"]').text("Update");
    const id = $(this).data("id");
    $.get(`/SalaryComponents/Get/${id}`, function (data) {
      $("#componentID").val(data.componentID);
      $("#componentName").val(data.componentName);
      $("#componentType").val(data.componentType);
      // Set dropdown to match the data value on edit
      if (data && typeof data.isTaxable === "boolean") {
        const taxableText = data.isTaxable ? "Yes" : "No";
        $("#isTaxable").val(taxableText); // selects the matching option
      }
      $("#salaryModalLabel").text("Edit Salary Component");
      $('#salaryForm button[type="submit"]').text("Update");
      $("#salaryModal").modal("show");
    });
  });

  $("#salaryForm").validate({
    rules: {
      ComponentName: "required",
      Componenttype: "required",
    },
    messages: {
      ComponentName: "Please enter the component name",
      Componenttype: "Please enter the component type",
    },
  });

  $("#salaryForm").submit(function (e) {
    e.preventDefault();
    if (!$(this).valid()) return;

    const componentId = $("#componentID").val().trim();
    const isEdit = componentId !== "";

    const component = {
      componentName: $("#componentName").val().trim(),
      componentType: $("#componentType").val().trim(),
      isTaxable: $("#isTaxable").val() === "Yes", // returns true if "Yes" is selected
    };

    if (isEdit) {
      component.componentID = parseInt(componentId);
    }

    const method = isEdit ? "PUT" : "POST";
    const url = isEdit
      ? `/SalaryComponents/Update/${componentId}`
      : "/SalaryComponents/Create";

    $.ajax({
      url: url,
      method: method,
      contentType: "application/json; charset=utf-8",
      data: JSON.stringify(component),
      success: function () {
        $("#salaryModal").modal("hide");
        table.ajax.reload();
      },
      error: function (xhr) {
        console.error("Error:", xhr.status, xhr.responseText);
        alert("Failed to save salary component.");
      },
    });
  });

  $("#salarycomponentTable").on("click", ".delete", function () {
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
          url: `/SalaryComponents/Delete/${id}`,
          method: "DELETE",
          success: function () {
            Swal.fire("Deleted!", "The component has been deleted.", "success");
            table.ajax.reload();
          },
          error: function () {
            Swal.fire("There was a problem deleting the component.", "error");
          },
        });
      }
    });
  });
});
