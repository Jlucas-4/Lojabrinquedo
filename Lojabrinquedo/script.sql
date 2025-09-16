create database EcomLoja;
drop database EcomLoja;
use EcomLoja;

create table produtos(
 Id int primary key auto_increment,
 Nome varchar(40),
Descricao varchar(40),
Preco decimal(10,2),
ImageUrl varchar(255),
Estoque int
);

create table pedido(
Id int primary key auto_increment ,
DataPedido datetime,
Total decimal(10,2),
Status varchar(50),
Endereco varchar(100),
FormaPagamento varchar(100),
Frete decimal (10,2)
);


create table itemPedido(
Id int primary key auto_increment ,
PedidoId int,
ProdutoId int,
Quantidade int,
PrecoUnitario decimal(10,2)
);

INSERT INTO produtos (Nome, Descricao, Preco, ImageUrl, Estoque)
VALUES ('Macaco de Pelucia', 'macaco marrom de pelucia', 120.00, '/img/01.jpg', 5),
('Labubu', 'brinquedo de pelucia', 120.00, '/img/02.jpg', 5),
('Panda de Pelucia', 'panda de pelucia', 120.00, '/img/03.jpg', 10),
('Jacare de Pelucia', 'jacare de pelucia', 120.00, '/img/04.jpg', 15),
('Ovelha de Pelucia', 'ovelha de pelucia', 120.00, '/img/05.jpg', 20),
('Arara de Pelucia', 'arara de pelucia', 120.00, '/img/06.jpg', 25);

select * from produtos;
select * from pedido;
select * from itemPedido;