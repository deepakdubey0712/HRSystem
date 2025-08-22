$(document).ready(function () {
  // loadEmployees();

  // function loadEmployees() {
  //   $.get("/Employees/GetAll", function (data) {
  //     const $empSelect = $("#EmployeeID");
  //     $empSelect
  //       .empty()
  //       .append('<option value="">-- Select Employee --</option>');
  //     data.forEach((emp) => {
  //       $empSelect.append(
  //         `<option value="${emp.employeeID}">${emp.name}</option>`
  //       );
  //     });
  //   });
  // }

  document
    .getElementById("EmployeeID")
    .addEventListener("change", function (e) {
      e.preventDefault();
      var selectedOption = this.options[this.selectedIndex];
      document.getElementById("employeeName").value =
        selectedOption.getAttribute("data-name");
    });

  $("#exportPdfBtn").click(function () {
    const employeeId = $("#EmployeeID").val();
    const month = $("#Month").val();
    const year = $("#Year").val();

    if (!employeeId || !month || !year) {
      alert("Please select Employee, Month, and Year.");
      return;
    }

    const url = `/Payslips/ExportToPdf?employeeId=${employeeId}&month=${month}&year=${year}`;
    window.open(url, "_blank");
  });

  let payslipRequest = null;

  $("#generatePayslipForm").on("submit", function (e) {
    e.preventDefault();

    payslipRequest = {
      employeeID: parseInt($("#EmployeeID").val()),
      month: parseInt($("#Month").val()),
      year: parseInt($("#Year").val()),
    };

    $("#loadingSpinner").show();

    $.ajax({
      url: "/Payslips/GeneratePayslipAsync",
      method: "POST",
      contentType: "application/json; charset=utf-8",
      data: JSON.stringify(payslipRequest),
      success: function (response) {
        debugger;
        $("#loadingSpinner").hide();
        const payslip = response.payslip;

        $("#payslipCard").show();

        $(".card-header").html(
          `<div class="d-flex justify-content-between align-items-center">
             <h5 class="mb-0">Payslip</h5>
            <small><strong>Date:</strong> ${new Date(
              payslip.payslipDate
            ).toLocaleDateString()}</small>
            </div>`
        );

        // $(".card-body").html(/* your HTML rendering logic */);

        // Update details
        $(".card-body").html(`
            <div class="mb-2"><strong>Employee Name:</strong> ${
              payslip.employeeName
            }</div>
            <div class="mb-2"><strong>Total Earnings:</strong> ₹${
              payslip.totalEarnings
            }</div>
            <div class="mb-2"><strong>Total Deductions:</strong> ₹${
              payslip.totalDeductions
            }</div>
            <div class="mb-2"><strong>Net Pay:</strong> ₹${payslip.netPay}</div>
            <hr class="my-2">
            <h6 class="mt-2">Components</h6>
            <div style="overflow-x: auto;">
            <table class="table table-bordered table-striped compact-table">
              <thead class="table-light">
                  <tr>
                      <th style="padding: 4px;">Type</th>
                      <th style="padding: 4px;">Name</th>
                      <th style="padding: 4px;">Amount (₹)</th>
                  </tr>
              </thead>
          <tbody>
              ${payslip.components
                .map(
                  (c) => `
                  <tr class="${c.type === "Summary" ? "table-success" : ""}">
                      <td style="padding: 4px;">${c.type}</td>
                      <td style="padding: 4px;">${c.name}</td>
                      <td style="padding: 4px;">${c.value}</td>
                  </tr>
              `
                )
                .join("")}
         </tbody>
      </table>
      </div>
    `);

        $(".card-footer").html(`
          <div class="d-flex justify-content-between align-items-center flex-wrap gap-2">
            <span class="text-success"></span>
            <div>
              <button id="exportPdfBtn" class="btn btn-sm btn-danger me-2">Export to PDF</button>
              <button onclick="window.print()" class="btn btn-sm btn-outline-secondary">Print</button>
            </div>
          </div>
      `);
      },
      error: function () {
        $("#loadingSpinner").hide();
        $(".card-footer").html(
          `<span class="text-danger">Error generating payslip. Please try again.</span>`
        );
      },
    });
  });

  $(document).on("click", "#exportPdfBtn", function () {
    if (!payslipRequest) {
      alert("No payslip data available to export.");
      return;
    }

    $.ajax({
      url: "/Payslips/ExportToPdf",
      method: "POST",
      contentType: "application/json; charset=utf-8",
      data: JSON.stringify(payslipRequest),
      xhrFields: {
        responseType: "blob",
      },
      success: function (data) {
        const blob = new Blob([data], { type: "application/pdf" });
        const link = document.createElement("a");
        link.href = window.URL.createObjectURL(blob);
        link.download = `Payslip_${payslipRequest.employeeID}_${payslipRequest.month}_${payslipRequest.year}.pdf`;
        link.click();
      },
      error: function () {
        alert("Failed to export PDF.");
      },
    });
  });
});
