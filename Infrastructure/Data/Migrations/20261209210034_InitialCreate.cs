using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "addresstypes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    addresstypename = table.Column<string>(type: "character varying(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_addresstypes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cities",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    firstname = table.Column<string>(type: "character varying(80)", unicode: false, maxLength: 80, nullable: false),
                    lastname = table.Column<string>(type: "character varying(80)", unicode: false, maxLength: 80, nullable: false),
                    email = table.Column<string>(type: "character varying(254)", unicode: false, maxLength: 254, nullable: false),
                    phone = table.Column<string>(type: "character varying(20)", unicode: false, maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "manufacturers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    manufacturername = table.Column<string>(type: "character varying(80)", unicode: false, maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_manufacturers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "postalcodes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(10)", unicode: false, maxLength: 10, nullable: false),
                    city_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_postalcodes", x => x.id);
                    table.ForeignKey(
                        name: "FK_postalcodes_cities_city_id",
                        column: x => x.city_id,
                        principalTable: "cities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cars",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    model = table.Column<string>(type: "character varying(80)", unicode: false, maxLength: 80, nullable: false),
                    modelyear = table.Column<int>(type: "integer", nullable: false),
                    registrationnumber = table.Column<string>(type: "character varying(20)", unicode: false, maxLength: 20, nullable: false),
                    color = table.Column<string>(type: "character varying(40)", unicode: false, maxLength: 40, nullable: false),
                    doors = table.Column<int>(type: "integer", nullable: false),
                    purchaseprice = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    sellingprice = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    haswintertires = table.Column<bool>(type: "boolean", nullable: false),
                    hassummertires = table.Column<bool>(type: "boolean", nullable: false),
                    numberofkeys = table.Column<int>(type: "integer", nullable: false),
                    hasallkeys = table.Column<bool>(type: "boolean", nullable: false),
                    manufacturer_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cars", x => x.id);
                    table.ForeignKey(
                        name: "FK_cars_manufacturers_manufacturer_id",
                        column: x => x.manufacturer_id,
                        principalTable: "manufacturers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "addresses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    addressline = table.Column<string>(type: "character varying(150)", unicode: false, maxLength: 150, nullable: false),
                    postalcode_id = table.Column<int>(type: "integer", nullable: false),
                    addresstype_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_addresses", x => x.id);
                    table.ForeignKey(
                        name: "FK_addresses_addresstypes_addresstype_id",
                        column: x => x.addresstype_id,
                        principalTable: "addresstypes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_addresses_postalcodes_postalcode_id",
                        column: x => x.postalcode_id,
                        principalTable: "postalcodes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cartransactions",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    car_id = table.Column<int>(type: "integer", nullable: false),
                    customer_id = table.Column<int>(type: "integer", nullable: false),
                    transaction_type = table.Column<int>(type: "integer", nullable: false),
                    transaction_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cartransactions", x => x.id);
                    table.ForeignKey(
                        name: "FK_cartransactions_cars_car_id",
                        column: x => x.car_id,
                        principalTable: "cars",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cartransactions_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "customeraddresses",
                columns: table => new
                {
                    address_id = table.Column<int>(type: "integer", nullable: false),
                    customer_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customeraddresses", x => new { x.address_id, x.customer_id });
                    table.ForeignKey(
                        name: "FK_customeraddresses_addresses_address_id",
                        column: x => x.address_id,
                        principalTable: "addresses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_customeraddresses_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "manufactureraddresses",
                columns: table => new
                {
                    address_id = table.Column<int>(type: "integer", nullable: false),
                    manufacturer_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_manufactureraddresses", x => new { x.address_id, x.manufacturer_id });
                    table.ForeignKey(
                        name: "FK_manufactureraddresses_addresses_address_id",
                        column: x => x.address_id,
                        principalTable: "addresses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_manufactureraddresses_manufacturers_manufacturer_id",
                        column: x => x.manufacturer_id,
                        principalTable: "manufacturers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_addresses_addresstype_id",
                table: "addresses",
                column: "addresstype_id");

            migrationBuilder.CreateIndex(
                name: "IX_addresses_postalcode_id",
                table: "addresses",
                column: "postalcode_id");

            migrationBuilder.CreateIndex(
                name: "IX_addresstypes_addresstypename",
                table: "addresstypes",
                column: "addresstypename",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cars_manufacturer_id",
                table: "cars",
                column: "manufacturer_id");

            migrationBuilder.CreateIndex(
                name: "IX_cars_registrationnumber",
                table: "cars",
                column: "registrationnumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cartransactions_car_id",
                table: "cartransactions",
                column: "car_id");

            migrationBuilder.CreateIndex(
                name: "IX_cartransactions_customer_id",
                table: "cartransactions",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_customeraddresses_customer_id",
                table: "customeraddresses",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_manufactureraddresses_manufacturer_id",
                table: "manufactureraddresses",
                column: "manufacturer_id");

            migrationBuilder.CreateIndex(
                name: "IX_manufacturers_manufacturername",
                table: "manufacturers",
                column: "manufacturername",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_postalcodes_city_id",
                table: "postalcodes",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_postalcodes_code_city_id",
                table: "postalcodes",
                columns: new[] { "code", "city_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cartransactions");

            migrationBuilder.DropTable(
                name: "customeraddresses");

            migrationBuilder.DropTable(
                name: "manufactureraddresses");

            migrationBuilder.DropTable(
                name: "cars");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "addresses");

            migrationBuilder.DropTable(
                name: "manufacturers");

            migrationBuilder.DropTable(
                name: "addresstypes");

            migrationBuilder.DropTable(
                name: "postalcodes");

            migrationBuilder.DropTable(
                name: "cities");
        }
    }
}
