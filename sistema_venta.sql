drop database if exists sistema_venta;
create database sistema_venta; 
use sistema_venta; 

create table productos(
	clave			int				primary key		auto_increment,
    codigo_barra	char(13)		not null	unique,
	nombre			varchar(60)		not null,
    descripcion		text			null,
    precio			decimal(10,2)	not null,
    existencia		int				not null,
    fecha_cad		date			null	default	(date_add(current_date, interval 1 month)),
    descontinuado	boolean 		not null	default	false,
    categoria 		enum('No especificada', 'Botanas', 'Refrescos', 'Jugos', 'Dulces','Otras bebidas') default 'No especificada'
);  

INSERT INTO productos 
(codigo_barra, nombre, fecha_cad, descripcion, precio, categoria, existencia)
VALUES
('7501014300405', 'Chocolate Abuelita', '2026-03-10', 'Tabletas de chocolate para preparar', 45.00, 'Dulces', 40),
('7501003302380', 'Té Manzanilla', '2030-08-06', 'Bolsas de té de manzanilla', 50.00, 'No especificada', 100),
('7500810036624', 'Tortillas de harina', '2027-06-15', 'Tortillas hechos con harina de trigo', 56.00, 'No especificada', 25),
('7501295600126', 'Leche entera', '2026-02-11', '1 litro de leche entera de vaca', 28.99, 'Otras bebidas', 66);

select * from productos; 
