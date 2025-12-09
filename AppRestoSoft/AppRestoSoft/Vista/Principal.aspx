<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Principal.aspx.cs" Inherits="AppRestoSoft.Vista.Principal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Restaurante La Guaca </title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/styles.css" rel="stylesheet" />

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg px-3">
            <img src="\Vista\Logo\Logo.jpg" alt="logo" width="160" height="160" />
            <div class="container-fluid d-flex align-items-center justify-content-between">
                <div class="dropdown">
                    <button class="btn btn-white" type="button" id="dropdownOpciones" data-bs-toggle="dropdown" aria-expanded="false">
                        <i class="bi bi-filter-left fs-1"></i>
                    </button>
                    <ul class="dropdown-menu" aria-labelledby="dropdownOpciones">
                        <h5>OPCIONES</h5>
                    </ul>
                </div>
                <div class="mx-auto">
                    <asp:Label ID="lblTitulo" runat="server" CssClass="Titulo-Paguina" Style="font-size: 5rem;">Restaurante La Guaca</asp:Label>
                    <div class="subtitulo-seccion">
                        <h2 class="subtitulo">Donde la Comida es un Tesoro...!!</h2>
                        <div class="separador-puntos">
                            <span>Nuestros platos Tipicos</span>
                        </div>
                    </div>

                </div>
                <div class="d-flex align-items-center gap-2">
                    <div class="dropdown">
                        <button class="btn btn-white" type="button" id="dropdownPerfil" data-bs-toggle="dropdown" aria-expanded="false">
                            <i class="bi bi-person-fill fs-4"></i>
                        </button>
                        <ul class="dropdown-menu dropdown-menu-end" aria-labelledby="dropdownPerfil">
                            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="text-dark dropdown-item" data-bd-target="#Login" OnClientClick="var Login = new bootstrap.Modal(document.getElementById('Login')); Login.show(); return false;" />
                            <asp:Button ID="btnRegister" runat="server" Text="Registrar" CssClass="text-dark dropdown-item" data-bd-target="#Registrar" OnClientClick="var Registrar = new bootstrap.Modal(document.getElementById('Registrar')); Registrar.show(); return false;" />
                            <asp:Button ID="btnSesion" runat="server" Text="Cerrar Sesión" CssClass="text-dark dropdown-item" OnClick="btnSesion_Click" />
                            <asp:Button ID="btnEditar" runat="server" Text="Cambiar Contraseña" CssClass="text-dark dropdown-item" OnClick="btnEditar_Click"/>
                        </ul>
                    </div>
                   <button runat="server" id="btnReserva" onserverclick="btnReserva_Click"
        class="btn rounded text-dark" style="background-color: #e0e0e0;" type="button">
    Reserva
    <img src="Imagenes/Mesa.png" alt="Mesa" style="width: 24px; height: 24px; margin-right: 5px;" />
</button>

         

                </div>
                <div>
                    <asp:Button ID="pageAdmin" runat="server" Text="Menu platos" CssClass="btn btn-success" OnClick="pageAdmin_Click" />
                </div>

                <div class="modal fade" id="Login" tabindex="-1" role="dialog" aria-labelledby="Iniciotext" aria-hidden="true">
                    <div class="modal-dialog" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title" id="Iniciotext">Login</h5>
                            </div>
                            <div class="modal-body">
                                <div class="container d-flex align-items-center justify-content-center">
                                    <div class="text-center mb-4">
                                        <i class="bi bi-person-circle display-1"></i>
                                        <h3 class="mt-2">Iniciar Sesión</h3>
                                        <div class="mb-3">
                                            <asp:Label ID="LblUsuario" runat="server" Text="Usuario" AssociatedControlID="txtUsuario" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" placeholder="Digite Email" TextMode="Email"></asp:TextBox>
                                            </div>
                                            <div class="mb-3">
                                                <asp:Label ID="LblContraseña" runat="server" Text="Contraseña" AssociatedControlID="txtContraseña" CssClass="form-label"></asp:Label>
                                                <div class="input-group">
                                                    <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                    <asp:TextBox ID="txtContraseña" runat="server" CssClass="form-control" placeholder="Digite Contraseña" TextMode="Password"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="d-grid">
                                                <asp:Button ID="btnLogearse" runat="server" Text="Iniciar Sesion" OnClick="btnIngreso" CssClass="btn btn-dark text-white" UseSubmitBehavior="false" /><br />
                                            </div>

                                           <a href="OlvidoContraseña.aspx" style="text-decoration:none; color:grey;font-size:smaller">¿no recuerdas tu contraseña?</a>


                                            <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>

                                        </div>

                                    </div>
                                </div>

                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="Cerrar1" runat="server" Text="Cerrar" class="btn btn-secondary" data-bs-dismiss="modal" />

                            </div>
                        </div>
                    </div>

                </div>
                <div class="modal fade" id="Registrar" tabindex="-1" role="dialog" aria-labelledby="Registrotext" aria-hidden="true">
                    <div class="modal-dialog" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title" id="Registrotext">Registrar</h5>
                            </div>
                            <div class="modal-body">
                                <div class="container d-flex align-items-center justify-content-center">
                                    <div class="text-center mb-4">
                                        <i class="bi bi-person-circle display-1 "></i>
                                        <h3 class="mt-2">Registrarse</h3>
                                        <div class="mb-3">
                                            <asp:Label ID="lblNombre" runat="server" Text="Nombre" AssociatedControlID="txtNombre" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Digite Nombre"></asp:TextBox>
                                            </div>
                                            <asp:Label ID="lblApellido" runat="server" Text="Apellido" AssociatedControlID="txtApellido" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control" placeholder="Digite Apellido"></asp:TextBox>
                                            </div>
                                            <asp:Label ID="lblTelefono" runat="server" Text="Telefono" AssociatedControlID="txtTelefono" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" placeholder="Digite Telefono"></asp:TextBox>
                                            </div>
                                            <asp:Label ID="lblCorreo" runat="server" Text="Correo" AssociatedControlID="txtCorreo" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" placeholder="Digite Correo" TextMode="Email"></asp:TextBox>
                                            </div>
                                            <asp:Label ID="lblContraseñaR" runat="server" Text="Contraseña" AssociatedControlID="txtContraseñaR" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtContraseñaR" runat="server" CssClass="form-control" placeholder="Digite Contraseña" TextMode="Password"></asp:TextBox>
                                            </div>

                                            <div class="d-grid">
                                                <asp:Button ID="btnRegistrar" runat="server" Text="Registrarse" OnClick="btnRegistro_Click" CssClass="btn btn-dark text-white" UseSubmitBehavior="false" /><br />

                                            </div>



                                            <asp:Label ID="lblMensaje2" runat="server" Text=""></asp:Label>

                                        </div>

                                    </div>
                                </div>

                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="Cerrar2" runat="server" Text="Cerrar" class="btn btn-secondary" data-bs-dismiss="modal" />
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </nav>

    </form>


    <section class="container mb-5">
        <div class="row row-cols-1 row-cols-md-3 g-4">
            <asp:Repeater ID="rptPlatos" runat="server">
                <ItemTemplate>
                    <div class="col">
                        <div class="card h-100 principal-cards text-white border border-secondary shadow-sm">
                            <img src='<%# Eval("imagen") ?? "placeholder.jpg" %>'
                                class="card-img-top" alt="Curso"
                                style="object-fit: cover; height: 200px;">

                            <div class="card-body">
                                <h5 class="card-title"><%# Eval("nombrePlato") %></h5>
                                <p><%# Eval("descripcion") %></p>
                                <p>Precio: $<%# Eval("precio") %></p>

                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>
    <section class="carrusel-fotos">
        <h2 class="titulo-galeria">Nuestro Ambiente</h2>

        <div class="carrusel-container">
            <div class="carrusel-track">
                <img src="/vista/logo/fotoFachada.jpg" class="carrusel-item" />
                <img src="/vista/logo/entrada.jpg" class="carrusel-item" />
                <img src="/vista/logo/salon.jpg" class="carrusel-item" />
                <img src="/vista/logo/foto.jpg" class="carrusel-item" />
                <img src="/vista/logo/prueba1.jpg" class="carrusel-item" />
                <img src="/vista/logo/prueba2.jpg" class="carrusel-item" />
                <img src="/vista/logo/prueba3.jpg" class="carrusel-item" />
                <img src="/vista/logo/prueba4.jpg" class="carrusel-item" />
                <img src="/vista/logo/prueba5.jpg" class="carrusel-item" />
                <img src="/vista/logo/prueba6.jpg" class="carrusel-item" />
            </div>
        </div>
    </section>


    <div class="ubicacion-seccion">
        <h2 class="subtitulo">¿Dónde estamos ubicados?</h2>
        <div class="mapa-container">
            <iframe
                src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3971.190798855206!2d-73.6355065252717!3d5.538698433823959!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x8e41d32fc21add5d%3A0x72158ed52ead3e0b!2sLa%20Guaca%20Caf%C3%A9%20Restaurante!5e0!3m2!1ses-419!2sco!4v1763930297297!5m2!1ses-419!2sco" width="600" height="450" style="border: 0;" allowfullscreen="" loading="lazy" referrerpolicy="no-referrer-when-downgrade"></>
      width="100%"
      height="350"
      style="border:0;"
      allowfullscreen=""
      loading="lazy"
      referrerpolicy="no-referrer-when-downgrade">
            </iframe>
        </div>
    </div>
    <div class="reseñas-seccion">
        <h2 class="titulo-conocenos">Conócenos</h2>
        <p>Conoce lo que dicen nuestros clientes sobre La Guaca Café Restaurante.</p>
        <a href="https://www.google.com/maps/place/La+Guaca+Caf%C3%A9+Restaurante+R%C3%A1quira/@5.538,-73.617,17z/data=!4m7!3m6!1s0x8e41d32fc21add5d:0x72158ed52ead3e0b!8m2!3d5.538!4d-73.617!9m1!1b1"
            target="_blank" class="btn-reseñas">Ver reseñas en Google Maps ⭐
        </a>
    </div>

    <div class="carrusel-testimonios">
        <h2 class="subtitulo">Lo que dicen nuestros visitantes</h2>
        <div class="carrusel-contenedor">
            <div class="carrusel-slider">
                <div class="testimonio-card">
                    <p>“La mejor mazamorra que he probado en mi vida.”</p>
                    <div class="estrellas">⭐⭐⭐⭐⭐</div>
                    <span>– María G.</span>
                </div>
                <div class="testimonio-card">
                    <p>“Un rincón de sabor auténtico en Boyacá.”</p>
                    <div class="estrellas">⭐⭐⭐⭐⭐</div>
                    <span>– Andrés R.</span>
                </div>
                <div class="testimonio-card">
                    <p>“Excelente atención y platos con historia.”</p>
                    <div class="estrellas">⭐⭐⭐⭐⭐</div>
                    <span>– Camila T.</span>
                </div>
            </div>
        </div>
    </div>
    <footer class="pie-pagina">
        <div class="contenedor-footer">
            <div class="info-contacto">
                <h3>Contáctanos</h3>
                <p><strong>Teléfono:</strong> +57 310 123 4567</p>
                <p><strong>Correo:</strong> RestauranteLaGuaca@gmail.com</p>
                <p><strong>Dirección:</strong> Calle 5 #12-34, Raquira, Boyacá</p>
            </div>

            <div class="redes-sociales">
                <h3>Síguenos</h3>
                <a href="link" target="_blank">Facebook</a>
                <a href="link" target="_blank">Instagram</a>
            </div>

            <div class="copyright">
                <p>&copy; 2025 Restaurante La Guaca Tradicional. </p>
            </div>
        </div>
    </footer>


    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

    <script>
        const track = document.querySelector(".carrusel-track");
        let items = document.querySelectorAll(".carrusel-item");


        track.innerHTML += track.innerHTML;
        items = document.querySelectorAll(".carrusel-item");

        let index = 0;
        const total = items.length / 2;

        function actualizarCarrusel() {
            items.forEach(img => img.classList.remove("active"));
            items[index].classList.add("active");

            const itemWidth = items[index].offsetWidth + 20;
            track.style.transform = `translateX(-${index * itemWidth}px)`;
        }

        function moverAutomatico() {
            index++;
            if (index >= total) {
                index = 0;


                track.style.transition = "none";
                actualizarCarrusel();

                setTimeout(() => {
                    track.style.transition = "transform 0.6s ease";
                }, 50);
            } else {
                actualizarCarrusel();
            }
        }

        track.style.transition = "transform 0.6s ease";
        actualizarCarrusel();
        setInterval(moverAutomatico, 3000);

    </script>



</body>
</html>
