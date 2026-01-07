using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicaAPI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class secondmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AtoClinicos",
                columns: table => new
                {
                    AtoClinicoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AtoClinicos", x => x.AtoClinicoId);
                });

            migrationBuilder.CreateTable(
                name: "Profissionais",
                columns: table => new
                {
                    ProfissionalId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Especialidade = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profissionais", x => x.ProfissionalId);
                });

            migrationBuilder.CreateTable(
                name: "SubsistemaSaudes",
                columns: table => new
                {
                    SubsistemaSaudeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubsistemaSaudes", x => x.SubsistemaSaudeId);
                });

            migrationBuilder.CreateTable(
                name: "Utilizadores",
                columns: table => new
                {
                    UtilizadorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroUtilizador = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FotografiaUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NomeCompleto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Genero = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Endereco = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoUtilizador = table.Column<int>(type: "int", nullable: false),
                    EstaRegistrado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilizadores", x => x.UtilizadorId);
                });

            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    PedidoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilizadorId = table.Column<int>(type: "int", nullable: true),
                    EstadoPedido = table.Column<int>(type: "int", nullable: false),
                    SubsistemaSaudeId = table.Column<int>(type: "int", nullable: false),
                    ProfissionalId = table.Column<int>(type: "int", nullable: true),
                    DataSolicitadaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataSolicitadaFim = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HoraSolicitada = table.Column<TimeSpan>(type: "time", nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.PedidoId);
                    table.ForeignKey(
                        name: "FK_Pedidos_Profissionais_ProfissionalId",
                        column: x => x.ProfissionalId,
                        principalTable: "Profissionais",
                        principalColumn: "ProfissionalId");
                    table.ForeignKey(
                        name: "FK_Pedidos_SubsistemaSaudes_SubsistemaSaudeId",
                        column: x => x.SubsistemaSaudeId,
                        principalTable: "SubsistemaSaudes",
                        principalColumn: "SubsistemaSaudeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pedidos_Utilizadores_UtilizadorId",
                        column: x => x.UtilizadorId,
                        principalTable: "Utilizadores",
                        principalColumn: "UtilizadorId");
                });

            migrationBuilder.CreateTable(
                name: "PedidoAtoClinicos",
                columns: table => new
                {
                    PedidoId = table.Column<int>(type: "int", nullable: false),
                    AtoClinicoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidoAtoClinicos", x => new { x.PedidoId, x.AtoClinicoId });
                    table.ForeignKey(
                        name: "FK_PedidoAtoClinicos_AtoClinicos_AtoClinicoId",
                        column: x => x.AtoClinicoId,
                        principalTable: "AtoClinicos",
                        principalColumn: "AtoClinicoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PedidoAtoClinicos_Pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "Pedidos",
                        principalColumn: "PedidoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AtoClinicos_Nome",
                table: "AtoClinicos",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PedidoAtoClinicos_AtoClinicoId",
                table: "PedidoAtoClinicos",
                column: "AtoClinicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_ProfissionalId",
                table: "Pedidos",
                column: "ProfissionalId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_SubsistemaSaudeId",
                table: "Pedidos",
                column: "SubsistemaSaudeId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_UtilizadorId",
                table: "Pedidos",
                column: "UtilizadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Profissionais_Nome",
                table: "Profissionais",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubsistemaSaudes_Nome",
                table: "SubsistemaSaudes",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Utilizadores_Email",
                table: "Utilizadores",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PedidoAtoClinicos");

            migrationBuilder.DropTable(
                name: "AtoClinicos");

            migrationBuilder.DropTable(
                name: "Pedidos");

            migrationBuilder.DropTable(
                name: "Profissionais");

            migrationBuilder.DropTable(
                name: "SubsistemaSaudes");

            migrationBuilder.DropTable(
                name: "Utilizadores");
        }
    }
}
