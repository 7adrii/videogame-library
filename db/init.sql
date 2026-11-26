drop database if exists videogames;
go

create database videogames;
go
use videogames;
go
-- Tabla de estudio
create table estudios (
    id int identity(1, 1) primary key,
    nombre varchar(100) not null,
    pais varchar(60) not null,
    independiente bit not null
);

-- Tabla de generos
create table generos (
    id int identity(1, 1) primary key,
    nombre varchar(50) not null
);

-- Tabla de consolas
create table consolas (
    id int identity(1, 1) primary key,
    nombre varchar(50) not null,
    fabricante varchar(50) not null
);

-- Tabla de videojuegos
create table videojuegos(
    id int identity(1, 1) primary key,
    nombre varchar(150) not null,
    metacritic int not null,
    precio_salida decimal(5, 2) not null,
    tiene_multijugador bit not null,
    fecha_lanzamiento datetime not null,

    estudio_id int not null,
    genero_id int not null,
    constraint fk_estudio_videojuego
        foreign key (estudio_id) references estudios(id) on delete cascade,
    constraint fk_genero_videojuego
        foreign key (genero_id) references generos(id) on delete cascade
);

-- Tabla personajes
create table personajes (
    id int identity(1, 1) primary key,
    nombre varchar(100) not null,
    es_jugable bit not null,
    nivel_poder int not null,

    videojuego_id int not null,
    constraint fk_videojuego_personaje
        foreign key (videojuego_id) references videojuegos(id) on delete cascade
);

-- Tabla intermedia N:N entre consolas y videojuegos
create table consola_videojuego (
    consola_id int not null,
    videojuego_id int not null,

    primary key (consola_id, videojuego_id),
    constraint fk_console_cv
        foreign key (consola_id) references consolas(id) on delete cascade,
    constraint fk_videojuego_cv
        foreign key (videojuego_id) references videojuegos(id) on delete cascade
);

-- Datos iniciales
insert into estudios (nombre, pais, independiente) values
('Riot Games', 'Estados Unidos', 0),
('Rockstar Games', 'Estados Unidos', 0),
('EA Sport', 'Canada', 0);

insert into generos (nombre) values
('Aventura'),
('Shooter'),
('Deportes');

insert into consolas (nombre, fabricante) VALUES
('Nintendo Switch', 'Nintendo'),
('PlayStation 5', 'Sony'),
('PC', 'Multiplataforma');

insert into videojuegos (nombre, metacritic, precio_salida, tiene_multijugador, fecha_lanzamiento, estudio_id, genero_id) values
('Valorant', 80, 0.00, 1, '2020-06-02 00:00:00', 1, 2),
('GTA VI', 98, 79.99, 1, '2026-11-19 00:00:00', 2, 1),
('EA Sport FC 26', 82, 69.99, 1,'2025-09-26 00:00:00', 3, 3);

insert into personajes (nombre, es_jugable, nivel_poder, videojuego_id) values
('Jett', 1, 90, 1),
('Lucia', 1, 85, 2),
('Jude Bellingham', 1, 92, 3);

insert into consola_videojuego (consola_id, videojuego_id) values
(3, 1),
(2, 2),
(1, 3),
(2, 3), 
(3, 3);