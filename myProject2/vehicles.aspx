<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="vehicles.aspx.cs" Inherits="myProject2.vehicles" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
<title>Vehicle Registration Sysytem </title>
<meta
  content="width=device-width, initial-scale=1.0, shrink-to-fit=no"
  name="viewport"
/>
<link
  rel="icon"
  href="assets/img/kaiadmin/favicon.ico"
  type="image/x-icon"
/>

<!-- Fonts and icons -->
<script src="assets/js/plugin/webfont/webfont.min.js"></script>
<script>
    WebFont.load({
        google: { families: ["Public Sans:300,400,500,600,700"] },
        custom: {
            families: [
                "Font Awesome 5 Solid",
                "Font Awesome 5 Regular",
                "Font Awesome 5 Brands",
                "simple-line-icons",
            ],
            urls: ["assets/css/fonts.min.css"],
        },
        active: function () {
            sessionStorage.fonts = true;
        },
    });
</script>

<!-- CSS Files -->
<link rel="stylesheet" href="assets/css/bootstrap.min.css" />
<link rel="stylesheet" href="assets/css/plugins.min.css" />
<link rel="stylesheet" href="assets/css/kaiadmin.min.css" />

<!-- CSS Just for demo purpose, don't include it in your project -->
<link rel="stylesheet" href="assets/css/demo.css" />
</head>
<body>
          <form id="form1" runat="server">

    
        <div class="wrapper">
  <!-- Sidebar -->
  <div class="sidebar" data-background-color="dark">
    <div class="sidebar-logo">
      <!-- Logo Header -->
      <div class="logo-header" data-background-color="dark">
        <a href="index.aspx" class="logo">
          <img
            src="assets/img/kaiadmin/logo_light.svg"
            alt="navbar brand"
            class="navbar-brand"
            height="20"
          />
        </a>
        <div class="nav-toggle">
          <button class="btn btn-toggle toggle-sidebar">
            <i class="gg-menu-right"></i>
          </button>
          <button class="btn btn-toggle sidenav-toggler">
            <i class="gg-menu-left"></i>
          </button>
        </div>
        <button class="topbar-toggler more">
          <i class="gg-more-vertical-alt"></i>
        </button>
      </div>
      <!-- End Logo Header -->
    </div>
    <div class="sidebar-wrapper scrollbar scrollbar-inner">
      <div class="sidebar-content">
        <ul class="nav nav-secondary">
          <li class="nav-item active">
            <a
              data-bs-toggle="collapse"
              href="#dashboard"
              class="collapsed"
              aria-expanded="false"
            >
              <i class="fas fa-home"></i>
              <p>Create User</p>
              <span class="caret"></span>
            </a>
            <div class="collapse" id="dashboard">
              <ul class="nav nav-collapse">
                <li>
                  <a href="user.aspx">
                    <span class="sub-item">Create User</span>
                  </a>
                </li>
              </ul>
            </div>
          <li class="nav-section">
              <span class="sidebar-mini-icon">
                <i class="fa fa-ellipsis-h"></i>
              </span>
              <h4 class="text-section">Registration</h4>
            </li>
            <li class="nav-item">
              <a data-bs-toggle="collapse" href="#base">
                <i class="fas fa-layer-group"></i>
                <p>Registration Form</p>
                <span class="caret"></span>
              </a>
              <div class="collapse" id="base">
                <ul class="nav nav-collapse">
                    <li>
                      <a href="owner.aspx">
                        <span class="sub-item">Owner</span>
                      </a>
                    </li>
                     <li>
                   <a href="address.aspx">
                     <span class="sub-item">Address</span>
                   </a>
                 </li>
                    <li>
                        <a href="vehicle.aspx">
                        <span class="sub-item">Vehicle</span>
                        </a>
                    </li>
                    <li>
                    <a href="offices.aspx">
                      <span class="sub-item">Offices</span>
                    </a>
                  </li>
                          <li>
                          <a href="regis.aspx">
                            <span class="sub-item">Registrations</span>
                          </a>
                        </li>
                </ul>
            </div>
          </li>
          <li class="nav-item">
            <a data-bs-toggle="collapse" href="#sidebarLayouts">
              <i class="fas fa-th-list"></i>
              <p>Financy</p>
              <span class="caret"></span>
            </a>
            <div class="collapse" id="sidebarLayouts">
              <ul class="nav nav-collapse">
                  <li>
  <a href="Py2.aspx">
    <span class="sub-item">Payment</span>
  </a>
</li>
       <li>
  <a href="fee1.aspx">
    <span class="sub-item">Fee</span>
  </a>
</li>
              </ul>
            </div>
          </li>
        </ul>
      </div>
    </div>
  </div>
  <!-- End Sidebar -->

  <div class="main-panel">
    <div class="main-header">
      <div class="main-header-logo">
        <!-- Logo Header -->
        <div class="logo-header" data-background-color="dark">
          <a href="index.html" class="logo">
            <img
              src="assets/img/kaiadmin/logo_light.svg"
              alt="navbar brand"
              class="navbar-brand"
              height="20"
            />
          </a>
          <div class="nav-toggle">
            <button class="btn btn-toggle toggle-sidebar">
              <i class="gg-menu-right"></i>
            </button>
            <button class="btn btn-toggle sidenav-toggler">
              <i class="gg-menu-left"></i>
            </button>
          </div>
          <button class="topbar-toggler more">
            <i class="gg-more-vertical-alt"></i>
          </button>
        </div>
        <!-- End Logo Header -->
      </div>
      <!-- Navbar Header -->
      <nav
        class="navbar navbar-header navbar-header-transparent navbar-expand-lg border-bottom"
      >
        <div class="container-fluid">
          <nav
            class="navbar navbar-header-left navbar-expand-lg navbar-form nav-search p-0 d-none d-lg-flex"
          >
            <div class="input-group">
              <div class="input-group-prepend">
                <button type="submit" class="btn btn-search pe-1">
                  <i class="fa fa-search search-icon"></i>
                </button>
              </div>
              <input
                type="text"
                placeholder="Search ..."
                class="form-control"
              />
            </div>
          </nav>

          <ul class="navbar-nav topbar-nav ms-md-auto align-items-center">
            <li
              class="nav-item topbar-icon dropdown hidden-caret d-flex d-lg-none"
            >
              <a
                class="nav-link dropdown-toggle"
                data-bs-toggle="dropdown"
                href="#"
                role="button"
                aria-expanded="false"
                aria-haspopup="true"
              >
                <i class="fa fa-search"></i>
              </a>
              <ul class="dropdown-menu dropdown-search animated fadeIn">
                <form class="navbar-left navbar-form nav-search">
                  <div class="input-group">
                    <input
                      type="text"
                      placeholder="Search ..."
                      class="form-control"
                    />
                  </div>
                </form>
              </ul>
            </li>
            <li class="nav-item topbar-icon dropdown hidden-caret">
              <a
                class="nav-link dropdown-toggle"
                href="#"
                id="messageDropdown"
                role="button"
                data-bs-toggle="dropdown"
                aria-haspopup="true"
                aria-expanded="false"
              >
                <i class="fa fa-envelope"></i>
              </a>
              <ul
                class="dropdown-menu messages-notif-box animated fadeIn"
                aria-labelledby="messageDropdown"
              >
                <li>
                  <div
                    class="dropdown-title d-flex justify-content-between align-items-center"
                  >
                    Messages
                    <a href="#" class="small">Mark all as read</a>
                  </div>
                </li>
                <li>
                  <div class="message-notif-scroll scrollbar-outer">
                    <div class="notif-center">
                      <a href="#">
                        <div class="notif-img">
                          <img
                            src="assets/img/jm_denis.jpg"
                            alt="Img Profile"
                          />
                        </div>
                        <div class="notif-content">
                          <span class="subject">Jimmy Denis</span>
                          <span class="block"> How are you ? </span>
                          <span class="time">5 minutes ago</span>
                        </div>
                      </a>
                      <a href="#">
                        <div class="notif-img">
                          <img
                            src="assets/img/chadengle.jpg"
                            alt="Img Profile"
                          />
                        </div>
                        <div class="notif-content">
                          <span class="subject">Chad</span>
                          <span class="block"> Ok, Thanks ! </span>
                          <span class="time">12 minutes ago</span>
                        </div>
                      </a>
                      <a href="#">
                        <div class="notif-img">
                          <img
                            src="assets/img/mlane.jpg"
                            alt="Img Profile"
                          />
                        </div>
                        <div class="notif-content">
                          <span class="subject">Jhon Doe</span>
                          <span class="block">
                            Ready for the meeting today...
                          </span>
                          <span class="time">12 minutes ago</span>
                        </div>
                      </a>
                      <a href="#">
                        <div class="notif-img">
                          <img
                            src="assets/img/talha.jpg"
                            alt="Img Profile"
                          />
                        </div>
                        <div class="notif-content">
                          <span class="subject">Talha</span>
                          <span class="block"> Hi, Apa Kabar ? </span>
                          <span class="time">17 minutes ago</span>
                        </div>
                      </a>
                    </div>
                  </div>
                </li>
                <li>
                  <a class="see-all" href="javascript:void(0);"
                    >See all messages<i class="fa fa-angle-right"></i>
                  </a>
                </li>
              </ul>
            </li>
            <li class="nav-item topbar-icon dropdown hidden-caret">
              <a
                class="nav-link dropdown-toggle"
                href="#"
                id="notifDropdown"
                role="button"
                data-bs-toggle="dropdown"
                aria-haspopup="true"
                aria-expanded="false"
              >
                <i class="fa fa-bell"></i>
                <span class="notification">4</span>
              </a>
              <ul
                class="dropdown-menu notif-box animated fadeIn"
                aria-labelledby="notifDropdown"
              >
                <li>
                  <div class="dropdown-title">
                    You have 4 new notification
                  </div>
                </li>
                <li>
                  <div class="notif-scroll scrollbar-outer">
                    <div class="notif-center">
                      <a href="#">
                        <div class="notif-icon notif-primary">
                          <i class="fa fa-user-plus"></i>
                        </div>
                        <div class="notif-content">
                          <span class="block"> New user registered </span>
                          <span class="time">5 minutes ago</span>
                        </div>
                      </a>
                      <a href="#">
                        <div class="notif-icon notif-success">
                          <i class="fa fa-comment"></i>
                        </div>
                        <div class="notif-content">
                          <span class="block">
                            Rahmad commented on Admin
                          </span>
                          <span class="time">12 minutes ago</span>
                        </div>
                      </a>
                      <a href="#">
                        <div class="notif-img">
                          <img
                            src="assets/img/profile2.jpg"
                            alt="Img Profile"
                          />
                        </div>
                        <div class="notif-content">
                          <span class="block">
                            Reza send messages to you
                          </span>
                          <span class="time">12 minutes ago</span>
                        </div>
                      </a>
                      <a href="#">
                        <div class="notif-icon notif-danger">
                          <i class="fa fa-heart"></i>
                        </div>
                        <div class="notif-content">
                          <span class="block"> Farrah liked Admin </span>
                          <span class="time">17 minutes ago</span>
                        </div>
                      </a>
                    </div>
                  </div>
                </li>
                <li>
                  <a class="see-all" href="javascript:void(0);"
                    >See all notifications<i class="fa fa-angle-right"></i>
                  </a>
                </li>
              </ul>
            </li>
            <li class="nav-item topbar-icon dropdown hidden-caret">
              <a
                class="nav-link"
                data-bs-toggle="dropdown"
                href="#"
                aria-expanded="false"
              >
                <i class="fas fa-layer-group"></i>
              </a>
              <div class="dropdown-menu quick-actions animated fadeIn">
                <div class="quick-actions-header">
                  <span class="title mb-1">Quick Actions</span>
                  <span class="subtitle op-7">Shortcuts</span>
                </div>
                <div class="quick-actions-scroll scrollbar-outer">
                  <div class="quick-actions-items">
                    <div class="row m-0">
                      <a class="col-6 col-md-4 p-0" href="#">
                        <div class="quick-actions-item">
                          <div class="avatar-item bg-danger rounded-circle">
                            <i class="far fa-calendar-alt"></i>
                          </div>
                          <span class="text">Calendar</span>
                        </div>
                      </a>
                      <a class="col-6 col-md-4 p-0" href="#">
                        <div class="quick-actions-item">
                          <div
                            class="avatar-item bg-warning rounded-circle"
                          >
                            <i class="fas fa-map"></i>
                          </div>
                          <span class="text">Maps</span>
                        </div>
                      </a>
                      <a class="col-6 col-md-4 p-0" href="#">
                        <div class="quick-actions-item">
                          <div class="avatar-item bg-info rounded-circle">
                            <i class="fas fa-file-excel"></i>
                          </div>
                          <span class="text">Reports</span>
                        </div>
                      </a>
                      <a class="col-6 col-md-4 p-0" href="#">
                        <div class="quick-actions-item">
                          <div
                            class="avatar-item bg-success rounded-circle"
                          >
                            <i class="fas fa-envelope"></i>
                          </div>
                          <span class="text">Emails</span>
                        </div>
                      </a>
                      <a class="col-6 col-md-4 p-0" href="#">
                        <div class="quick-actions-item">
                          <div
                            class="avatar-item bg-primary rounded-circle"
                          >
                            <i class="fas fa-file-invoice-dollar"></i>
                          </div>
                          <span class="text">Invoice</span>
                        </div>
                      </a>
                      <a class="col-6 col-md-4 p-0" href="#">
                        <div class="quick-actions-item">
                          <div
                            class="avatar-item bg-secondary rounded-circle"
                          >
                            <i class="fas fa-credit-card"></i>
                          </div>
                          <span class="text">Payments</span>
                        </div>
                      </a>
                    </div>
                  </div>
                </div>
              </div>
            </li>

           <li class="nav-item topbar-user dropdown hidden-caret">
          <a class="dropdown-toggle profile-pic" data-bs-toggle="dropdown" href="#" aria-expanded="false">
            <div class="avatar-sm"></div>
            <span class="profile-username">
              <span class="op-7">Hi,</span>
              <span class="fw-bold"><asp:Label ID="lblUsername" runat="server"></asp:Label></span>
            </span>
          </a>
          <ul class="dropdown-menu dropdown-user animated fadeIn">
            <div class="dropdown-user-scroll scrollbar-outer">
              <li>
                <div class="user-box">
                  <div class="avatar-lg">
                    <img src="assets/img/profile.jpg" alt="image profile" class="avatar-img rounded" />
                  </div>
                  <div class="u-text">
                    <h4><asp:Label ID="lblFullname" runat="server"></asp:Label></h4>
                    <p class="text-muted"><asp:Label ID="lblEmail" runat="server"></asp:Label></p>
                  </div>
                </div>
              </li>
              <li>
                <div class="dropdown-divider"></div>
                <a class="dropdown-item" href="#">My Profile</a>
                <!-- Logout Button -->
                <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="dropdown-item"/>
              </li>
            </div>
          </ul>
        </li>
          </ul>
        </div>
      </nav>
      <!-- End Navbar -->
    </div>

    <div class="container">
      <div class="page-inner">
        <div
          class="d-flex align-items-left align-items-md-center flex-column flex-md-row pt-2 pb-4"
        >
          <div>
            <h3 class="fw-bold mb-3">Dashboard</h3>
            <h6 class="op-7 mb-2">Free Bootstrap 5 Admin Dashboard</h6>
          </div>
          <div class="ms-md-auto py-2 py-md-0">
               
       <button class="btn btn-info"  data-bs-toggle="modal"
 data-bs-target="#addUserModal">
           Search
       </button>
            <a href="#" class="btn btn-label-info btn-round me-2">Manage</a>
            <a href="#" class="btn btn-primary btn-round"
               data-bs-toggle="modal"
               data-bs-target="#addUserModal">
               Add User
            </a>

          </div>
        </div>
        
      </div>
        <section class="content">
              <div class="container-fluid">
                <!-- Small boxes (Stat box) -->
               <div class="container">
                      
                                 <div class="row">
                                     <!-- Modal -->
                                        <div class="modal fade" id="addUserModal" tabindex="-1" aria-hidden="true">
                                          <div class="modal-dialog modal-lg modal-dialog-centered">
                                            <div class="modal-content">

                                              <div class="modal-header bg-primary text-white">
                                                <h5 class="modal-title">Create vehicles</h5>
                                                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                                              </div>

                                              <div class="modal-body">

                                                <!-- FORM START -->

                                                  <div class="form-group mb-2">
                                                    <label>plate_number</label>
                                                    <asp:TextBox ID="txtplatenum" CssClass="form-control"
                                                      placeholder="Enter  plate_number" runat="server" />
                                                  </div>

                                                <div class="form-group mb-2">
                                                  <label>owner name </label>
                                                  <asp:DropDownList ID="ddl1" CssClass="form-control" runat="server">
                                                    <asp:ListItem>Select Address</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                  </asp:DropDownList>
                                                </div>

                                                  <div class="form-group mb-2">
                                                  <label>Type Name </label>
                                                  <asp:DropDownList ID="ddl2" CssClass="form-control" runat="server">
                                                    <asp:ListItem>Select Type Name</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                  </asp:DropDownList>
                                                </div>
                                                  <div class="form-group mb-2">
                                                      <label>Brand Name </label>
                                                      <asp:DropDownList ID="ddl3" CssClass="form-control" runat="server">
                                                        <asp:ListItem>Select Address</asp:ListItem>
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                      </asp:DropDownList>
                                                    </div>
                                                  <div class="form-group mb-2">
                                                  <label>Model Name </label>
                                                  <asp:DropDownList ID="ddl4" CssClass="form-control" runat="server">
                                                    <asp:ListItem>Select Address</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                  </asp:DropDownList>
                                                </div>
                                                  <div class="form-group mb-2">
                                                      <label>Color </label>
                                                      <asp:DropDownList ID="ddl5" CssClass="form-control" runat="server">
                                                        <asp:ListItem>Select Address</asp:ListItem>
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                      </asp:DropDownList>
                                                    </div>
                                                  <div class="form-group mb-2">
                                                    <label>Date</label>
                                                    <asp:TextBox ID="txtdate" CssClass="form-control"
                                                      TextMode="Date" runat="server" />
                                                  </div>

                                                  <asp:Label ID="Label1" runat="server" CssClass="text-primary fw-bold"></asp:Label>

                                                  <div class="mt-3 text-end">
                                                    <asp:Button ID="btn_register" CssClass="btn btn-primary"
                                                      runat="server" Text="Registration" OnClick="btn_register_Click" />
                                                    <asp:Button ID="btn_update" CssClass="btn btn-warning"
                                                    runat="server" Text="Update"
                                                    OnClick="btn_update_Click" />

                                                    <asp:Button ID="btn_delete" CssClass="btn btn-danger"
                                                      runat="server" Text="Delete" OnClick="btn_delete_Click" />
                                                  </div>

                                              

                                              </div>

                                            </div>
                                          </div>
                                        </div>

                                           <div class="col-12">
                                                    <div class="row">
                                                        <div class="col-4">
                                                         <asp:TextBox ID="txtuserID" class="form-control" placeholder="Enter Search Person"  runat="server" />

                                                        </div>
            
                                                        </div>

                                                                  <div class="card shadow-sm mb-4">
                                                                              <div class="card-header bg-primary text-white">
                                                                                  <h5 class="mb-0">Owner List</h5>
                                                                              </div>                                                        
                                                                              <div class="table-responsive">
                                                                    <asp:GridView ID="GridView2" runat="server"
                                                                                CssClass="table table-bordered table-hover"
                                                                                AutoGenerateColumns="false"
                                                                                DataKeyNames="vehicle_id"
                                                                                OnRowCommand="GridView2_RowCommand" >

                                                                                <Columns>
                                                                                    <asp:BoundField DataField="vehicle_id" HeaderText="ID" />
                                                                                    <asp:BoundField DataField="plate_number" HeaderText="Plate Number" />
                                                                                    <asp:BoundField DataField="full_name" HeaderText="Full Name" />
                                                                                    <asp:BoundField DataField="type_name" HeaderText="Type " />
                                                                                    <asp:BoundField DataField="brand_name" HeaderText="Brand " />
                                                                                    <asp:BoundField DataField="model_name" HeaderText="Model " />
                                                                                    <asp:BoundField DataField="color_name" HeaderText="Color " />
                                                                                    <asp:BoundField DataField="manufacture_year" HeaderText="Date" />


                                                                                    <asp:TemplateField HeaderText="Action">
                                                                                        <ItemTemplate>
                                                                                            <asp:LinkButton ID="btnEdit" runat="server"
                                                                                                CssClass="btn btn-sm btn-warning"
                                                                                                CommandName="EditUser"
                                                                                                CommandArgument='<%# Eval("vehicle_id") %>'>
                                                                                                Update
                                                                                            </asp:LinkButton>

                                                                                            <asp:LinkButton ID="btnDelete" runat="server"
                                                                                                CssClass="btn btn-sm btn-danger ms-1"
                                                                                                CommandName="DeleteUser"
                                                                                                CommandArgument='<%# Eval("vehicle_id") %>'
                                                                                                OnClientClick="return confirm('Are you sure?')">
                                                                                                Delete
                                                                                            </asp:LinkButton>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>

                                                                                </Columns>
                                                                            </asp:GridView>

                                                              </div>
                                                                              </div>


                                                            </div>
                                     </form>
  <!-- FORM END -->
                                         </div>

     
                                         </div>

            
                            </div>
                            

               </div>
              </div><!-- /.container-fluid -->
            </section>
    </div>

    <footer class="footer">
      <div class="container-fluid d-flex justify-content-between">
        <div class="copyright">
          2024, made with <i class="fa fa-heart heart text-danger"></i> by
          <a href="https://gabaxeyedtech.com/">GabaxeyEdTech</a>.
        </div>
        <div>
          Distributed by
          <a target="_blank" href="https://somaliprogramtalent.com/">Gabxey Vehicles</a>.
        </div>
      </div>
    </footer>
  </div>

  <!-- Custom template | don't include it in your project! -->
  
  <!-- End Custom template -->
</div>
</body>
     <script src="assets/js/core/jquery-3.7.1.min.js"></script>
 <script src="assets/js/core/popper.min.js"></script>
 <script src="assets/js/core/bootstrap.min.js"></script>

 <!-- jQuery Scrollbar -->
 <script src="assets/js/plugin/jquery-scrollbar/jquery.scrollbar.min.js"></script>

 <!-- Chart JS -->
 <script src="assets/js/plugin/chart.js/chart.min.js"></script>

 <!-- jQuery Sparkline -->
 <script src="assets/js/plugin/jquery.sparkline/jquery.sparkline.min.js"></script>

 <!-- Chart Circle -->
 <script src="assets/js/plugin/chart-circle/circles.min.js"></script>

 <!-- Datatables -->
 <script src="assets/js/plugin/datatables/datatables.min.js"></script>

 <!-- Bootstrap Notify -->
 <script src="assets/js/plugin/bootstrap-notify/bootstrap-notify.min.js"></script>

 <!-- jQuery Vector Maps -->
 <script src="assets/js/plugin/jsvectormap/jsvectormap.min.js"></script>
 <script src="assets/js/plugin/jsvectormap/world.js"></script>

 <!-- Sweet Alert -->
 <script src="assets/js/plugin/sweetalert/sweetalert.min.js"></script>

 <!-- Kaiadmin JS -->
 <script src="assets/js/kaiadmin.min.js"></script>

 <!-- Kaiadmin DEMO methods, don't include it in your project! -->

</html>



