using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnLex.Data.Migrations
{
    /// <inheritdoc />
    public partial class V1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Token = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Acao",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Nome = table.Column<string>(type: "varchar(150)", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Acao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Anotacao",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Descricao = table.Column<string>(type: "varchar(8000)", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime", nullable: false),
                    Privado = table.Column<bool>(type: "bit", nullable: false),
                    ResponsavelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AtendimentoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Anotacao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "varchar(250)", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Configuracao",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SmtpServidor = table.Column<string>(type: "varchar(150)", nullable: false),
                    SmtpPorta = table.Column<int>(type: "int", nullable: false),
                    SmtpUsuario = table.Column<string>(type: "varchar(150)", nullable: false),
                    SmtpSenha = table.Column<string>(type: "varchar(50)", nullable: false),
                    SmtpSsl = table.Column<bool>(type: "bit", nullable: false),
                    FromNome = table.Column<string>(type: "varchar(150)", nullable: false),
                    FromEmail = table.Column<string>(type: "varchar(150)", nullable: false),
                    Logo = table.Column<string>(type: "varchar(250)", nullable: false),
                    NomeEmpresa = table.Column<string>(type: "varchar(150)", nullable: false),
                    RazaoSocial = table.Column<string>(type: "varchar(150)", nullable: false),
                    Cnpj = table.Column<string>(type: "varchar(20)", nullable: false),
                    Endereco = table.Column<string>(type: "varchar(150)", nullable: false),
                    Telefone = table.Column<string>(type: "varchar(20)", nullable: false),
                    Email = table.Column<string>(type: "varchar(150)", nullable: false),
                    Site = table.Column<string>(type: "varchar(150)", nullable: false),
                    Whatsapp = table.Column<string>(type: "varchar(20)", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configuracao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Configuracao_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Configuracao_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Equipe",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Nome = table.Column<string>(type: "varchar(150)", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Equipe_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Equipe_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Etiqueta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Nome = table.Column<string>(type: "varchar(150)", nullable: false),
                    Cor = table.Column<string>(type: "varchar(7)", nullable: false),
                    MostrarEmTodosRecursos = table.Column<bool>(type: "bit", nullable: false),
                    Recursos = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etiqueta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Etiqueta_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Etiqueta_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Foro",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Nome = table.Column<string>(type: "varchar(150)", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Foro", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Foro_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Foro_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Pasta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Nome = table.Column<string>(type: "varchar(150)", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pasta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pasta_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Pasta_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Pessoa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TipoPessoa = table.Column<int>(type: "int", nullable: false),
                    RazaoSocial = table.Column<string>(type: "varchar(100)", nullable: false),
                    NomeFantasia = table.Column<string>(type: "varchar(100)", nullable: true),
                    Perfil = table.Column<int>(type: "int", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pessoa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pessoa_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Pessoa_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Qualificacao",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Nome = table.Column<string>(type: "varchar(150)", nullable: false),
                    TipoPolo = table.Column<int>(type: "int", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Qualificacao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Qualificacao_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Qualificacao_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Vara",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Nome = table.Column<string>(type: "varchar(150)", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vara", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vara_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vara_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Caso",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PastaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Titulo = table.Column<string>(type: "varchar(150)", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Observacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResponsavelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoAcesso = table.Column<int>(type: "int", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Caso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Caso_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Caso_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Caso_Pasta_PastaId",
                        column: x => x.PastaId,
                        principalTable: "Pasta",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Caso_Pessoa_ResponsavelId",
                        column: x => x.ResponsavelId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Complemento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nascimento = table.Column<DateTime>(type: "date", nullable: true),
                    Empresa = table.Column<string>(type: "varchar(100)", nullable: true),
                    Profissao = table.Column<string>(type: "varchar(100)", nullable: true),
                    AtividadeEconomica = table.Column<string>(type: "varchar(20)", nullable: true),
                    EstadoCivil = table.Column<string>(type: "varchar(20)", nullable: true),
                    Tratamento = table.Column<int>(type: "int", nullable: true),
                    Codigo = table.Column<string>(type: "varchar(20)", nullable: true),
                    NomePai = table.Column<string>(type: "varchar(100)", nullable: true),
                    NomeMae = table.Column<string>(type: "varchar(100)", nullable: true),
                    Naturalidade = table.Column<string>(type: "varchar(100)", nullable: true),
                    Nacionalidade = table.Column<string>(type: "varchar(100)", nullable: true),
                    Comentarios = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Complemento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Complemento_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Complemento_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Complemento_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Credencial",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(30)", nullable: true),
                    Usuario = table.Column<string>(type: "varchar(150)", nullable: true),
                    Senha = table.Column<string>(type: "varchar(500)", nullable: true),
                    Comentarios = table.Column<string>(type: "varchar(250)", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Credencial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Credencial_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Credencial_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Credencial_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Documentacao",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InscricaoFederal = table.Column<string>(type: "varchar(14)", nullable: true),
                    InscricaoEstadual = table.Column<string>(type: "varchar(20)", nullable: true),
                    InscricaoMunicipal = table.Column<string>(type: "varchar(20)", nullable: true),
                    OptanteSimples = table.Column<bool>(type: "bit", nullable: true),
                    Rg = table.Column<string>(type: "varchar(20)", nullable: true),
                    Ctps = table.Column<string>(type: "varchar(40)", nullable: true),
                    Pis = table.Column<string>(type: "varchar(20)", nullable: true),
                    TituloEleitor = table.Column<string>(type: "varchar(20)", nullable: true),
                    Cnh = table.Column<string>(type: "varchar(20)", nullable: true),
                    Passaporte = table.Column<string>(type: "varchar(20)", nullable: true),
                    CertidaoReservista = table.Column<string>(type: "varchar(20)", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documentacao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documentacao_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Documentacao_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Documentacao_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Email",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoEmail = table.Column<int>(type: "int", nullable: true),
                    Valor = table.Column<string>(type: "varchar(150)", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Email", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Email_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Email_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Email_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Endereco",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoEndereco = table.Column<int>(type: "int", nullable: true),
                    Cep = table.Column<string>(type: "varchar(8)", nullable: true),
                    Logradouro = table.Column<string>(type: "varchar(150)", nullable: true),
                    Numero = table.Column<string>(type: "varchar(10)", nullable: true),
                    Complemento = table.Column<string>(type: "varchar(20)", nullable: true),
                    Bairro = table.Column<string>(type: "varchar(100)", nullable: true),
                    Cidade = table.Column<string>(type: "varchar(100)", nullable: true),
                    Uf = table.Column<string>(type: "varchar(2)", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Endereco", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Endereco_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Endereco_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Endereco_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EquipePessoa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EquipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipePessoa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipePessoa_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EquipePessoa_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EquipePessoa_Equipe_EquipeId",
                        column: x => x.EquipeId,
                        principalTable: "Equipe",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EquipePessoa_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Nota",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Titulo = table.Column<string>(type: "varchar(50)", nullable: true),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nota", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Nota_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Nota_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Nota_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Site",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Valor = table.Column<string>(type: "varchar(150)", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Site", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Site_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Site_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Site_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Telefone",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoTelefone = table.Column<int>(type: "int", nullable: true),
                    Numero = table.Column<string>(type: "varchar(11)", nullable: true),
                    Operadora = table.Column<string>(type: "varchar(20)", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Telefone", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Telefone_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Telefone_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Telefone_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Atendimento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Assunto = table.Column<string>(type: "varchar(150)", nullable: false),
                    ResponsavelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CasoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DataInicio = table.Column<DateTime>(type: "datetime", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Prioridade = table.Column<int>(type: "int", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atendimento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Atendimento_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Atendimento_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Atendimento_Caso_CasoId",
                        column: x => x.CasoId,
                        principalTable: "Caso",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Atendimento_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Atendimento_Pessoa_ResponsavelId",
                        column: x => x.ResponsavelId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CasoAcessoEnvolvido",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CasoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasoAcessoEnvolvido", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CasoAcessoEnvolvido_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoAcessoEnvolvido_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoAcessoEnvolvido_Caso_CasoId",
                        column: x => x.CasoId,
                        principalTable: "Caso",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoAcessoEnvolvido_Equipe_EquipeId",
                        column: x => x.EquipeId,
                        principalTable: "Equipe",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoAcessoEnvolvido_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CasoCliente",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CasoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QualificacaoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Principal = table.Column<bool>(type: "bit", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasoCliente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CasoCliente_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoCliente_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoCliente_Caso_CasoId",
                        column: x => x.CasoId,
                        principalTable: "Caso",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoCliente_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoCliente_Qualificacao_QualificacaoId",
                        column: x => x.QualificacaoId,
                        principalTable: "Qualificacao",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CasoEnvolvido",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CasoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QualificacaoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasoEnvolvido", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CasoEnvolvido_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoEnvolvido_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoEnvolvido_Caso_CasoId",
                        column: x => x.CasoId,
                        principalTable: "Caso",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoEnvolvido_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasoEnvolvido_Qualificacao_QualificacaoId",
                        column: x => x.QualificacaoId,
                        principalTable: "Qualificacao",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CasoEtiqueta",
                columns: table => new
                {
                    CasoEtiquetasId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CasosId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasoEtiqueta", x => new { x.CasoEtiquetasId, x.CasosId });
                    table.ForeignKey(
                        name: "FK_CasoEtiqueta_Caso_CasosId",
                        column: x => x.CasosId,
                        principalTable: "Caso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CasoEtiqueta_Etiqueta_CasoEtiquetasId",
                        column: x => x.CasoEtiquetasId,
                        principalTable: "Etiqueta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Prazo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Titulo = table.Column<string>(type: "varchar(45)", nullable: false),
                    DataLimite = table.Column<DateTime>(type: "date", nullable: false),
                    Alerta = table.Column<int>(type: "int", nullable: false),
                    TipoAlerta = table.Column<string>(type: "varchar(45)", nullable: false),
                    Observacao = table.Column<string>(type: "varchar(200)", nullable: false),
                    CasoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ResponsavelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prazo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prazo_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Prazo_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Prazo_Caso_CasoId",
                        column: x => x.CasoId,
                        principalTable: "Caso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Prazo_Pessoa_ResponsavelId",
                        column: x => x.ResponsavelId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Processo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CasoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoInstancia = table.Column<int>(type: "int", nullable: true),
                    Numero = table.Column<string>(type: "varchar(50)", nullable: false),
                    Juizo = table.Column<long>(type: "bigint", nullable: true),
                    VaraId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ForoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AcaoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Link = table.Column<string>(type: "varchar(150)", nullable: false),
                    ValorCausa = table.Column<decimal>(type: "money", nullable: true),
                    DataDistribuicao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValorCondenacao = table.Column<decimal>(type: "money", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Processo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Processo_Acao_AcaoId",
                        column: x => x.AcaoId,
                        principalTable: "Acao",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Processo_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Processo_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Processo_Caso_CasoId",
                        column: x => x.CasoId,
                        principalTable: "Caso",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Processo_Foro_ForoId",
                        column: x => x.ForoId,
                        principalTable: "Foro",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Processo_Vara_VaraId",
                        column: x => x.VaraId,
                        principalTable: "Vara",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ContaBancaria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ComplementoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoContaBancaria = table.Column<int>(type: "int", nullable: true),
                    Banco = table.Column<string>(type: "varchar(100)", nullable: true),
                    Agencia = table.Column<string>(type: "varchar(10)", nullable: true),
                    Conta = table.Column<string>(type: "varchar(20)", nullable: true),
                    Pix = table.Column<string>(type: "varchar(50)", nullable: true),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContaBancaria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContaBancaria_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContaBancaria_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContaBancaria_Complemento_ComplementoId",
                        column: x => x.ComplementoId,
                        principalTable: "Complemento",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AtendimentoCliente",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AtendimentoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Principal = table.Column<bool>(type: "bit", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AtendimentoCliente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AtendimentoCliente_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AtendimentoCliente_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AtendimentoCliente_Atendimento_AtendimentoId",
                        column: x => x.AtendimentoId,
                        principalTable: "Atendimento",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AtendimentoCliente_Pessoa_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AtendimentoEtiqueta",
                columns: table => new
                {
                    AtendimentoEtiquetasId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AtendimentosId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AtendimentoEtiqueta", x => new { x.AtendimentoEtiquetasId, x.AtendimentosId });
                    table.ForeignKey(
                        name: "FK_AtendimentoEtiqueta_Atendimento_AtendimentosId",
                        column: x => x.AtendimentosId,
                        principalTable: "Atendimento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AtendimentoEtiqueta_Etiqueta_AtendimentoEtiquetasId",
                        column: x => x.AtendimentoEtiquetasId,
                        principalTable: "Etiqueta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tarefa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Descricao = table.Column<string>(type: "varchar(200)", nullable: false),
                    Data = table.Column<DateTime>(type: "date", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: true),
                    Prioridade = table.Column<int>(type: "int", nullable: false),
                    CasoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AtendimentoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ResponsavelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tarefa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tarefa_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tarefa_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tarefa_Atendimento_AtendimentoId",
                        column: x => x.AtendimentoId,
                        principalTable: "Atendimento",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tarefa_Caso_CasoId",
                        column: x => x.CasoId,
                        principalTable: "Caso",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tarefa_Pessoa_ResponsavelId",
                        column: x => x.ResponsavelId,
                        principalTable: "Pessoa",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PrazoEtiqueta",
                columns: table => new
                {
                    PrazoEtiquetaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrazosId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrazoEtiqueta", x => new { x.PrazoEtiquetaId, x.PrazosId });
                    table.ForeignKey(
                        name: "FK_PrazoEtiqueta_Etiqueta_PrazoEtiquetaId",
                        column: x => x.PrazoEtiquetaId,
                        principalTable: "Etiqueta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PrazoEtiqueta_Prazo_PrazosId",
                        column: x => x.PrazosId,
                        principalTable: "Prazo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EtiquetaTarefa",
                columns: table => new
                {
                    TarefaEtiquetaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TarefasId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EtiquetaTarefa", x => new { x.TarefaEtiquetaId, x.TarefasId });
                    table.ForeignKey(
                        name: "FK_EtiquetaTarefa_Etiqueta_TarefaEtiquetaId",
                        column: x => x.TarefaEtiquetaId,
                        principalTable: "Etiqueta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EtiquetaTarefa_Tarefa_TarefasId",
                        column: x => x.TarefasId,
                        principalTable: "Tarefa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Acao_AlteradoPorId",
                table: "Acao",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Acao_CriadoPorId",
                table: "Acao",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Anotacao_AlteradoPorId",
                table: "Anotacao",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Anotacao_AtendimentoId",
                table: "Anotacao",
                column: "AtendimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Anotacao_CriadoPorId",
                table: "Anotacao",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Anotacao_PessoaId",
                table: "Anotacao",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Anotacao_ResponsavelId",
                table: "Anotacao",
                column: "ResponsavelId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_PessoaId",
                table: "AspNetUsers",
                column: "PessoaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Atendimento_AlteradoPorId",
                table: "Atendimento",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Atendimento_CasoId",
                table: "Atendimento",
                column: "CasoId");

            migrationBuilder.CreateIndex(
                name: "IX_Atendimento_CriadoPorId",
                table: "Atendimento",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Atendimento_PessoaId",
                table: "Atendimento",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Atendimento_ResponsavelId",
                table: "Atendimento",
                column: "ResponsavelId");

            migrationBuilder.CreateIndex(
                name: "IX_AtendimentoCliente_AlteradoPorId",
                table: "AtendimentoCliente",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_AtendimentoCliente_AtendimentoId",
                table: "AtendimentoCliente",
                column: "AtendimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_AtendimentoCliente_CriadoPorId",
                table: "AtendimentoCliente",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_AtendimentoCliente_PessoaId",
                table: "AtendimentoCliente",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_AtendimentoEtiqueta_AtendimentosId",
                table: "AtendimentoEtiqueta",
                column: "AtendimentosId");

            migrationBuilder.CreateIndex(
                name: "IX_Caso_AlteradoPorId",
                table: "Caso",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Caso_CriadoPorId",
                table: "Caso",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Caso_PastaId",
                table: "Caso",
                column: "PastaId");

            migrationBuilder.CreateIndex(
                name: "IX_Caso_ResponsavelId",
                table: "Caso",
                column: "ResponsavelId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoAcessoEnvolvido_AlteradoPorId",
                table: "CasoAcessoEnvolvido",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoAcessoEnvolvido_CasoId",
                table: "CasoAcessoEnvolvido",
                column: "CasoId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoAcessoEnvolvido_CriadoPorId",
                table: "CasoAcessoEnvolvido",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoAcessoEnvolvido_EquipeId",
                table: "CasoAcessoEnvolvido",
                column: "EquipeId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoAcessoEnvolvido_PessoaId",
                table: "CasoAcessoEnvolvido",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoCliente_AlteradoPorId",
                table: "CasoCliente",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoCliente_CasoId",
                table: "CasoCliente",
                column: "CasoId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoCliente_CriadoPorId",
                table: "CasoCliente",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoCliente_PessoaId",
                table: "CasoCliente",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoCliente_QualificacaoId",
                table: "CasoCliente",
                column: "QualificacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoEnvolvido_AlteradoPorId",
                table: "CasoEnvolvido",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoEnvolvido_CasoId",
                table: "CasoEnvolvido",
                column: "CasoId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoEnvolvido_CriadoPorId",
                table: "CasoEnvolvido",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoEnvolvido_PessoaId",
                table: "CasoEnvolvido",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoEnvolvido_QualificacaoId",
                table: "CasoEnvolvido",
                column: "QualificacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_CasoEtiqueta_CasosId",
                table: "CasoEtiqueta",
                column: "CasosId");

            migrationBuilder.CreateIndex(
                name: "IX_Complemento_AlteradoPorId",
                table: "Complemento",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Complemento_CriadoPorId",
                table: "Complemento",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Complemento_PessoaId",
                table: "Complemento",
                column: "PessoaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Configuracao_AlteradoPorId",
                table: "Configuracao",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Configuracao_CriadoPorId",
                table: "Configuracao",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_ContaBancaria_AlteradoPorId",
                table: "ContaBancaria",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_ContaBancaria_ComplementoId",
                table: "ContaBancaria",
                column: "ComplementoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContaBancaria_CriadoPorId",
                table: "ContaBancaria",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Credencial_AlteradoPorId",
                table: "Credencial",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Credencial_CriadoPorId",
                table: "Credencial",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Credencial_PessoaId",
                table: "Credencial",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentacao_AlteradoPorId",
                table: "Documentacao",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentacao_CriadoPorId",
                table: "Documentacao",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentacao_PessoaId",
                table: "Documentacao",
                column: "PessoaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Email_AlteradoPorId",
                table: "Email",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Email_CriadoPorId",
                table: "Email",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Email_PessoaId",
                table: "Email",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Endereco_AlteradoPorId",
                table: "Endereco",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Endereco_CriadoPorId",
                table: "Endereco",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Endereco_PessoaId",
                table: "Endereco",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipe_AlteradoPorId",
                table: "Equipe",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipe_CriadoPorId",
                table: "Equipe",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipePessoa_AlteradoPorId",
                table: "EquipePessoa",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipePessoa_CriadoPorId",
                table: "EquipePessoa",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipePessoa_EquipeId",
                table: "EquipePessoa",
                column: "EquipeId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipePessoa_PessoaId",
                table: "EquipePessoa",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Etiqueta_AlteradoPorId",
                table: "Etiqueta",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Etiqueta_CriadoPorId",
                table: "Etiqueta",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_EtiquetaTarefa_TarefasId",
                table: "EtiquetaTarefa",
                column: "TarefasId");

            migrationBuilder.CreateIndex(
                name: "IX_Foro_AlteradoPorId",
                table: "Foro",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Foro_CriadoPorId",
                table: "Foro",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Nota_AlteradoPorId",
                table: "Nota",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Nota_CriadoPorId",
                table: "Nota",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Nota_PessoaId",
                table: "Nota",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Pasta_AlteradoPorId",
                table: "Pasta",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Pasta_CriadoPorId",
                table: "Pasta",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Pessoa_AlteradoPorId",
                table: "Pessoa",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Pessoa_CriadoPorId",
                table: "Pessoa",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Prazo_AlteradoPorId",
                table: "Prazo",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Prazo_CasoId",
                table: "Prazo",
                column: "CasoId");

            migrationBuilder.CreateIndex(
                name: "IX_Prazo_CriadoPorId",
                table: "Prazo",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Prazo_ResponsavelId",
                table: "Prazo",
                column: "ResponsavelId");

            migrationBuilder.CreateIndex(
                name: "IX_PrazoEtiqueta_PrazosId",
                table: "PrazoEtiqueta",
                column: "PrazosId");

            migrationBuilder.CreateIndex(
                name: "IX_Processo_AcaoId",
                table: "Processo",
                column: "AcaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Processo_AlteradoPorId",
                table: "Processo",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Processo_CasoId",
                table: "Processo",
                column: "CasoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Processo_CriadoPorId",
                table: "Processo",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Processo_ForoId",
                table: "Processo",
                column: "ForoId");

            migrationBuilder.CreateIndex(
                name: "IX_Processo_VaraId",
                table: "Processo",
                column: "VaraId");

            migrationBuilder.CreateIndex(
                name: "IX_Qualificacao_AlteradoPorId",
                table: "Qualificacao",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Qualificacao_CriadoPorId",
                table: "Qualificacao",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Site_AlteradoPorId",
                table: "Site",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Site_CriadoPorId",
                table: "Site",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Site_PessoaId",
                table: "Site",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarefa_AlteradoPorId",
                table: "Tarefa",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarefa_AtendimentoId",
                table: "Tarefa",
                column: "AtendimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarefa_CasoId",
                table: "Tarefa",
                column: "CasoId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarefa_CriadoPorId",
                table: "Tarefa",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarefa_ResponsavelId",
                table: "Tarefa",
                column: "ResponsavelId");

            migrationBuilder.CreateIndex(
                name: "IX_Telefone_AlteradoPorId",
                table: "Telefone",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Telefone_CriadoPorId",
                table: "Telefone",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Telefone_PessoaId",
                table: "Telefone",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Vara_AlteradoPorId",
                table: "Vara",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Vara_CriadoPorId",
                table: "Vara",
                column: "CriadoPorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Acao_AspNetUsers_AlteradoPorId",
                table: "Acao",
                column: "AlteradoPorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Acao_AspNetUsers_CriadoPorId",
                table: "Acao",
                column: "CriadoPorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Anotacao_AspNetUsers_AlteradoPorId",
                table: "Anotacao",
                column: "AlteradoPorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Anotacao_AspNetUsers_CriadoPorId",
                table: "Anotacao",
                column: "CriadoPorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Anotacao_Atendimento_AtendimentoId",
                table: "Anotacao",
                column: "AtendimentoId",
                principalTable: "Atendimento",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Anotacao_Pessoa_PessoaId",
                table: "Anotacao",
                column: "PessoaId",
                principalTable: "Pessoa",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Anotacao_Pessoa_ResponsavelId",
                table: "Anotacao",
                column: "ResponsavelId",
                principalTable: "Pessoa",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Pessoa_PessoaId",
                table: "AspNetUsers",
                column: "PessoaId",
                principalTable: "Pessoa",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pessoa_AspNetUsers_AlteradoPorId",
                table: "Pessoa");

            migrationBuilder.DropForeignKey(
                name: "FK_Pessoa_AspNetUsers_CriadoPorId",
                table: "Pessoa");

            migrationBuilder.DropTable(
                name: "Anotacao");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AtendimentoCliente");

            migrationBuilder.DropTable(
                name: "AtendimentoEtiqueta");

            migrationBuilder.DropTable(
                name: "CasoAcessoEnvolvido");

            migrationBuilder.DropTable(
                name: "CasoCliente");

            migrationBuilder.DropTable(
                name: "CasoEnvolvido");

            migrationBuilder.DropTable(
                name: "CasoEtiqueta");

            migrationBuilder.DropTable(
                name: "Configuracao");

            migrationBuilder.DropTable(
                name: "ContaBancaria");

            migrationBuilder.DropTable(
                name: "Credencial");

            migrationBuilder.DropTable(
                name: "Documentacao");

            migrationBuilder.DropTable(
                name: "Email");

            migrationBuilder.DropTable(
                name: "Endereco");

            migrationBuilder.DropTable(
                name: "EquipePessoa");

            migrationBuilder.DropTable(
                name: "EtiquetaTarefa");

            migrationBuilder.DropTable(
                name: "Nota");

            migrationBuilder.DropTable(
                name: "PrazoEtiqueta");

            migrationBuilder.DropTable(
                name: "Processo");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "Site");

            migrationBuilder.DropTable(
                name: "Telefone");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Qualificacao");

            migrationBuilder.DropTable(
                name: "Complemento");

            migrationBuilder.DropTable(
                name: "Equipe");

            migrationBuilder.DropTable(
                name: "Tarefa");

            migrationBuilder.DropTable(
                name: "Etiqueta");

            migrationBuilder.DropTable(
                name: "Prazo");

            migrationBuilder.DropTable(
                name: "Acao");

            migrationBuilder.DropTable(
                name: "Foro");

            migrationBuilder.DropTable(
                name: "Vara");

            migrationBuilder.DropTable(
                name: "Atendimento");

            migrationBuilder.DropTable(
                name: "Caso");

            migrationBuilder.DropTable(
                name: "Pasta");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Pessoa");
        }
    }
}
