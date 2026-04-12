CREATE TABLE ROL(
	IdRol INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	Nombre varchar(50),
	FechaRegistro TIMESTAMP DEFAULT NOW()
);

CREATE TABLE MENU(
	IdMenu INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	Nombre VARCHAR(50),
	Icono VARCHAR(50),
	URL VARCHAR(50)
);

CREATE TABLE MENUROL(
	IdMenuRol INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	IdMenu INT references MENU(IdMenu),
	IdRol INT references ROL(IdRol),
	Icono VARCHAR(50),
	URL VARCHAR(50)
);

CREATE TABLE USUARIO(
	IdUsuario INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	NombreCompleto varchar(50),
	Correo varchar(50),
	Clave varchar(50),
	IdRol INT references ROL(IdRol),
	esActivo bit,
	FechaRegistro TIMESTAMP DEFAULT NOW()
);
CREATE TABLE CATEGORIA(
	IdCategoria INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	Nombre varchar(50),
	esActivo bit,
	FechaRegistro TIMESTAMP DEFAULT NOW()
);

CREATE TABLE PRODUCTO(
	IdProducto INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	codigo varchar(50),
	Nombre varchar(50),
	Descripcion varchar(50),
	IdCategoria INT references CATEGORIA(IdCategoria),
	Stock INT NOT NULL default 0,
	PrecioCompra DECIMAL(10,2) default 0,
	PrecioVenta DECIMAL(10,2) default 0,
	esActivo bit,
	FechaRegistro TIMESTAMP DEFAULT NOW()
);

CREATE TABLE NUMERODOCUMENTO(
	IdNumeroDocumento INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	UltimoNumero INT NOT NULL,
	FechaRegistro TIMESTAMP DEFAULT NOW()
);


CREATE TABLE VENTA(
	IdVenta INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	NumeroDocumento varchar(50),
	TipoPago decimal(10,2),
	Total decimal(10,2),
	FechaRegistro TIMESTAMP DEFAULT NOW()
);


CREATE TABLE DETALLE_VENTA(
	IdDetalleVenta INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	IdVenta INT references VENTA(IdVenta),
	IdProducto INT references PRODUCTO(IdProducto),
	Precio DECIMAL(10,2),
	Cantidad INT,
	Subtotal decimal(10,2),
	FechaRegistro TIMESTAMP DEFAULT NOW()
);
