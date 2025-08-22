// Load Roles after full page load
window.onload = function () {
  loadRoles(); // ✅ This is fine
};

// DOM Ready: Attach form handlers
$(document).ready(function () {
  // LOGIN FORM SUBMIT
  $("#loginForm").submit(function (e) {
    e.preventDefault();

    const loginData = {
      username: $("#Username").val(),
      password: $("#Password").val(),
    };

    $.ajax({
      url: "/Auth/Login",
      method: "POST",
      contentType: "application/json",
      data: JSON.stringify(loginData),
      success: function () {
        window.location.href = "/Employees/Index";
      },
      error: function (xhr) {
        const errorMsg = xhr.responseText || "Invalid username or password.";
        $("#loginError").html(`<div class="alert alert-danger">${errorMsg}</div>`);
      },
    });
  });

  // REGISTER FORM SUBMIT
  $("#registerForm").submit(function (e) {
    e.preventDefault();

    // ✅ Call validation only on submit
    if (!validateRegisterForm()) {
      return;
    }

    const registerData = {
      username: $("#Username").val(),
      email: $("#Email").val(),
      password: $("#Password").val(),
      confirmPassword: $("#ConfirmPassword").val(),
      role: $("#Role").val(),
    };

    $.ajax({
      url: "/Auth/Register",
      method: "POST",
      contentType: "application/json",
      data: JSON.stringify(registerData),
      success: function () {
        window.location.href = "/Auth/Login";
      },
      error: function (xhr) {
        const errorMsg = xhr.responseText || "Registration failed.";
        $("#registerError").html(`<div class="alert alert-danger">${errorMsg}</div>`);
      },
    });
  });
});

// Separate validation function
function validateRegisterForm() {
  const username = $("#Username").val();
  const email = $("#Email").val();
  const password = $("#Password").val();
  const confirmPassword = $("#ConfirmPassword").val();
  const role = $("#Role").val();

  if (!username || !email || !password || !confirmPassword || !role) {
    $("#registerError").text("All fields are required.");
    return false;
  }

  if (password !== confirmPassword) {
    $("#registerError").text("Passwords do not match.");
    return false;
  }

  return true;
}

// Load Roles
function loadRoles() {
  $.get("/Roles/GetAll", function (data) {
    const $roleSelect = $("#RoleID");
    $roleSelect.empty().append('<option value="">-- Select Role --</option>');
    data.forEach((role) => {
      $roleSelect.append(`<option value="${role.id}">${role.name}</option>`);
    });
  });
}
