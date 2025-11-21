// Script para insertar datos de demo
// Ejecutar: mongosh insert-sample-data.js



// Limpiar colecciones existentes
db.owners.deleteMany({});
db.properties.deleteMany({});

// Insertar Owners
var owners = [
  {
    _id: ObjectId("507f1f77bcf86cd799439011"),
    name: "María González",
    address: "Calle Principal 123, Ciudad",
    photo: "https://example.com/photos/maria.jpg",
    birthday: ISODate("1985-03-15T00:00:00Z")
  },
  {
    _id: ObjectId("507f1f77bcf86cd799439012"), 
    name: "Carlos Rodríguez",
    address: "Avenida Central 456, Metropolis",
    photo: "https://example.com/photos/carlos.jpg",
    birthday: ISODate("1978-07-22T00:00:00Z")
  },
  {
    _id: ObjectId("507f1f77bcf86cd799439013"),
    name: "Ana Martínez",
    address: "Plaza Mayor 789, Villa",
    photo: "https://example.com/photos/ana.jpg",
    birthday: ISODate("1990-11-30T00:00:00Z")
  },
  {
    _id: ObjectId("507f1f77bcf86cd799439014"),
    name: "David López",
    address: "Boulevard Norte 321, Urbano",
    photo: "https://example.com/photos/david.jpg", 
    birthday: ISODate("1982-05-10T00:00:00Z")
  },
  {
    _id: ObjectId("507f1f77bcf86cd799439015"),
    name: "Laura Sánchez",
    address: "Camino Real 654, Residencial",
    photo: "https://example.com/photos/laura.jpg",
    birthday: ISODate("1988-09-18T00:00:00Z")
  }
];

db.owners.insertMany(owners);
print("✅ " + owners.length + " owners insertados");

// Insertar Properties
var properties = [
  {
    _id: ObjectId("607f1f77bcf86cd799439101"),
    name: "Villa Moderna en la Playa",
    address: "Avenida del Mar 123, Costa del Sol",
    price: 350000,
    codeInternal: "PROP-001",
    year: 2020,
    idOwner: ObjectId("507f1f77bcf86cd799439011")
  },
  {
    _id: ObjectId("607f1f77bcf86cd799439102"),
    name: "Apartamento Céntrico",
    address: "Calle Centro 456, Downtown",
    price: 185000,
    codeInternal: "PROP-002", 
    year: 2018,
    idOwner: ObjectId("507f1f77bcf86cd799439012")
  },
  {
    _id: ObjectId("607f1f77bcf86cd799439103"),
    name: "Casa Familiar con Jardín",
    address: "Barrio Jardines 789, Residencial",
    price: 275000,
    codeInternal: "PROP-003",
    year: 2015,
    idOwner: ObjectId("507f1f77bcf86cd799439013")
  },
  {
    _id: ObjectId("607f1f77bcf86cd799439104"),
    name: "Penthouse de Lujo",
    address: "Torre Diamante 101, Zona Premium",
    price: 750000,
    codeInternal: "PROP-004",
    year: 2022,
    idOwner: ObjectId("507f1f77bcf86cd799439014")
  },
  {
    _id: ObjectId("607f1f77bcf86cd799439105"),
    name: "Duplex Acogedor",
    address: "Calle Arboleda 222, Barrio Norte",
    price: 220000,
    codeInternal: "PROP-005",
    year: 2019,
    idOwner: ObjectId("507f1f77bcf86cd799439015")
  },
  {
    _id: ObjectId("607f1f77bcf86cd799439106"),
    name: "Villa Panorámica Montaña",
    address: "Carretera Serrana 333, Sierra",
    price: 420000,
    codeInternal: "PROP-006",
    year: 2017,
    idOwner: ObjectId("507f1f77bcf86cd799439011")
  },
  {
    _id: ObjectId("607f1f77bcf86cd799439107"),
    name: "Estudio Moderno",
    address: "Avenida Juvenil 444, Zona Joven",
    price: 95000,
    codeInternal: "PROP-007",
    year: 2021,
    idOwner: ObjectId("507f1f77bcf86cd799439012")
  },
  {
    _id: ObjectId("607f1f77bcf86cd799439108"),
    name: "Casa Colonial Restaurada",
    address: "Plaza Histórica 555, Centro Antiguo",
    price: 310000,
    codeInternal: "PROP-008",
    year: 2010,
    idOwner: ObjectId("507f1f77bcf86cd799439013")
  },
  {
    _id: ObjectId("607f1f77bcf86cd799439109"),
    name: "Ático con Terraza",
    address: "Edificio Altura 666, Vista Ciudad",
    price: 290000,
    codeInternal: "PROP-009",
    year: 2020,
    idOwner: ObjectId("507f1f77bcf86cd799439014")
  },
  {
    _id: ObjectId("607f1f77bcf86cd799439110"),
    name: "Chalet Familiar",
    address: "Urbanización Paz 777, Periferia",
    price: 380000,
    codeInternal: "PROP-010",
    year: 2016,
    idOwner: ObjectId("507f1f77bcf86cd799439015")
  }
];

db.properties.insertMany(properties);
print("✅ " + properties.length + " propiedades insertadas");







// Limpiar colección existente
db.propertyImages.deleteMany({});

// IDs de propiedades existentes (debes ajustar estos IDs según tus datos)
var propertyIds = [
    ObjectId("607f1f77bcf86cd799439101"),
    ObjectId("607f1f77bcf86cd799439102"),
    ObjectId("607f1f77bcf86cd799439103"),
    ObjectId("607f1f77bcf86cd799439104"),
    ObjectId("607f1f77bcf86cd799439105"),
    ObjectId("607f1f77bcf86cd799439106"),
    ObjectId("607f1f77bcf86cd799439107"),
    ObjectId("607f1f77bcf86cd799439108"),
    ObjectId("607f1f77bcf86cd799439109"),
    ObjectId("607f1f77bcf86cd799439110")
];

// Imágenes de propiedades
var propertyImages = [
    // Villa Moderna en la Playa (4 imágenes)
    {
        _id: ObjectId("707f1f77bcf86cd799439201"),
        idProperty: propertyIds[0],
        file: "https://images.unsplash.com/photo-1613977257363-707ba9348227?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-15T10:00:00Z"),
        order: 1
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439202"),
        idProperty: propertyIds[0],
        file: "https://images.unsplash.com/photo-1570129477492-45c003edd2be?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-15T10:05:00Z"),
        order: 2
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439203"),
        idProperty: propertyIds[0],
        file: "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-15T10:10:00Z"),
        order: 3
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439204"),
        idProperty: propertyIds[0],
        file: "https://images.unsplash.com/photo-1513584684374-8bab748fbf90?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-15T10:15:00Z"),
        order: 4
    },

    // Apartamento Céntrico (3 imágenes)
    {
        _id: ObjectId("707f1f77bcf86cd799439205"),
        idProperty: propertyIds[1],
        file: "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-16T09:00:00Z"),
        order: 1
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439206"),
        idProperty: propertyIds[1],
        file: "https://images.unsplash.com/photo-1484154218962-a197022b5858?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-16T09:05:00Z"),
        order: 2
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439207"),
        idProperty: propertyIds[1],
        file: "https://images.unsplash.com/photo-1560185127-6ed189bf02f4?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-16T09:10:00Z"),
        order: 3
    },

    // Casa Familiar con Jardín (5 imágenes)
    {
        _id: ObjectId("707f1f77bcf86cd799439208"),
        idProperty: propertyIds[2],
        file: "https://images.unsplash.com/photo-1518780664697-55e3ad937233?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-17T14:00:00Z"),
        order: 1
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439209"),
        idProperty: propertyIds[2],
        file: "https://images.unsplash.com/photo-1494526585095-c41746248156?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-17T14:05:00Z"),
        order: 2
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439210"),
        idProperty: propertyIds[2],
        file: "https://images.unsplash.com/photo-1513584684374-8bab748fbf90?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-17T14:10:00Z"),
        order: 3
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439211"),
        idProperty: propertyIds[2],
        file: "https://images.unsplash.com/photo-1570129477492-45c003edd2be?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-17T14:15:00Z"),
        order: 4
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439212"),
        idProperty: propertyIds[2],
        file: "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-17T14:20:00Z"),
        order: 5
    },

    // Penthouse de Lujo (4 imágenes)
    {
        _id: ObjectId("707f1f77bcf86cd799439213"),
        idProperty: propertyIds[3],
        file: "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-18T11:00:00Z"),
        order: 1
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439214"),
        idProperty: propertyIds[3],
        file: "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-18T11:05:00Z"),
        order: 2
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439215"),
        idProperty: propertyIds[3],
        file: "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-18T11:10:00Z"),
        order: 3
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439216"),
        idProperty: propertyIds[3],
        file: "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-18T11:15:00Z"),
        order: 4
    },

    // Duplex Acogedor (3 imágenes)
    {
        _id: ObjectId("707f1f77bcf86cd799439217"),
        idProperty: propertyIds[4],
        file: "https://images.unsplash.com/photo-1630699144867-37acec97f7c2?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-19T13:00:00Z"),
        order: 1
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439218"),
        idProperty: propertyIds[4],
        file: "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-19T13:05:00Z"),
        order: 2
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439219"),
        idProperty: propertyIds[4],
        file: "https://images.unsplash.com/photo-1600566753190-17f0baa2a6c3?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-19T13:10:00Z"),
        order: 3
    },

    // Villa Panorámica Montaña (4 imágenes)
    {
        _id: ObjectId("707f1f77bcf86cd799439220"),
        idProperty: propertyIds[5],
        file: "https://images.unsplash.com/photo-1449824913935-59a10b8d2000?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-20T15:00:00Z"),
        order: 1
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439221"),
        idProperty: propertyIds[5],
        file: "https://images.unsplash.com/photo-1472224371017-08207f84aaae?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-20T15:05:00Z"),
        order: 2
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439222"),
        idProperty: propertyIds[5],
        file: "https://images.unsplash.com/photo-1464822759844-d62ed505c1f9?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-20T15:10:00Z"),
        order: 3
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439223"),
        idProperty: propertyIds[5],
        file: "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-20T15:15:00Z"),
        order: 4
    },

    // Estudio Moderno (2 imágenes)
    {
        _id: ObjectId("707f1f77bcf86cd799439224"),
        idProperty: propertyIds[6],
        file: "https://images.unsplash.com/photo-1523413363573-84e5dcc5a9d9?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-21T12:00:00Z"),
        order: 1
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439225"),
        idProperty: propertyIds[6],
        file: "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-21T12:05:00Z"),
        order: 2
    },

    // Casa Colonial Restaurada (4 imágenes)
    {
        _id: ObjectId("707f1f77bcf86cd799439226"),
        idProperty: propertyIds[7],
        file: "https://images.unsplash.com/photo-1513584684374-8bab748fbf90?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-22T16:00:00Z"),
        order: 1
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439227"),
        idProperty: propertyIds[7],
        file: "https://images.unsplash.com/photo-1570129477492-45c003edd2be?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-22T16:05:00Z"),
        order: 2
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439228"),
        idProperty: propertyIds[7],
        file: "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-22T16:10:00Z"),
        order: 3
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439229"),
        idProperty: propertyIds[7],
        file: "https://images.unsplash.com/photo-1494526585095-c41746248156?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-22T16:15:00Z"),
        order: 4
    },

    // Ático con Terraza (3 imágenes)
    {
        _id: ObjectId("707f1f77bcf86cd799439230"),
        idProperty: propertyIds[8],
        file: "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-23T17:00:00Z"),
        order: 1
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439231"),
        idProperty: propertyIds[8],
        file: "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-23T17:05:00Z"),
        order: 2
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439232"),
        idProperty: propertyIds[8],
        file: "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-23T17:10:00Z"),
        order: 3
    },

    // Chalet Familiar (5 imágenes)
    {
        _id: ObjectId("707f1f77bcf86cd799439233"),
        idProperty: propertyIds[9],
        file: "https://images.unsplash.com/photo-1518780664697-55e3ad937233?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-24T18:00:00Z"),
        order: 1
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439234"),
        idProperty: propertyIds[9],
        file: "https://images.unsplash.com/photo-1494526585095-c41746248156?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-24T18:05:00Z"),
        order: 2
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439235"),
        idProperty: propertyIds[9],
        file: "https://images.unsplash.com/photo-1513584684374-8bab748fbf90?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-24T18:10:00Z"),
        order: 3
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439236"),
        idProperty: propertyIds[9],
        file: "https://images.unsplash.com/photo-1570129477492-45c003edd2be?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-24T18:15:00Z"),
        order: 4
    },
    {
        _id: ObjectId("707f1f77bcf86cd799439237"),
        idProperty: propertyIds[9],
        file: "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800",
        enabled: true,
        createdAt: ISODate("2024-01-24T18:20:00Z"),
        order: 5
    }
];

db.propertyImages.insertMany(propertyImages);




// IDs de propiedades existentes (debes ajustar estos IDs según tus datos)
var propertyIds = [
    ObjectId("607f1f77bcf86cd799439101"), // Villa Moderna en la Playa
    ObjectId("607f1f77bcf86cd799439102"), // Apartamento Céntrico
    ObjectId("607f1f77bcf86cd799439103"), // Casa Familiar con Jardín
    ObjectId("607f1f77bcf86cd799439104"), // Penthouse de Lujo
    ObjectId("607f1f77bcf86cd799439105"), // Duplex Acogedor
    ObjectId("607f1f77bcf86cd799439106"), // Villa Panorámica Montaña
    ObjectId("607f1f77bcf86cd799439107"), // Estudio Moderno
    ObjectId("607f1f77bcf86cd799439108"), // Casa Colonial Restaurada
    ObjectId("607f1f77bcf86cd799439109"), // Ático con Terraza
    ObjectId("607f1f77bcf86cd799439110")  // Chalet Familiar
];

// Trazas de propiedades (historial de ventas/transacciones)
var propertyTraces = [
    // Villa Moderna en la Playa - Historial extenso
    {
        _id: ObjectId("807f1f77bcf86cd799439301"),
        idProperty: propertyIds[0],
        dateSale: ISODate("2020-05-15T00:00:00Z"),
        name: "Venta Inicial - Constructora",
        value: 280000,
        tax: 28000,
        createdAt: ISODate("2020-05-15T10:00:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439302"),
        idProperty: propertyIds[0],
        dateSale: ISODate("2021-08-22T00:00:00Z"),
        name: "Primera Reventa - Familia Rodríguez",
        value: 320000,
        tax: 32000,
        createdAt: ISODate("2021-08-22T14:30:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439303"),
        idProperty: propertyIds[0],
        dateSale: ISODate("2023-11-10T00:00:00Z"),
        name: "Venta Actual - Inversor Extranjero",
        value: 350000,
        tax: 35000,
        createdAt: ISODate("2023-11-10T09:15:00Z")
    },

    // Apartamento Céntrico - Dos transacciones
    {
        _id: ObjectId("807f1f77bcf86cd799439304"),
        idProperty: propertyIds[1],
        dateSale: ISODate("2018-03-10T00:00:00Z"),
        name: "Compra Inicial - Desarrolladora",
        value: 150000,
        tax: 15000,
        createdAt: ISODate("2018-03-10T11:20:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439305"),
        idProperty: propertyIds[1],
        dateSale: ISODate("2022-07-18T00:00:00Z"),
        name: "Venta a Profesional Joven",
        value: 185000,
        tax: 18500,
        createdAt: ISODate("2022-07-18T16:45:00Z")
    },

    // Casa Familiar con Jardín - Historial familiar
    {
        _id: ObjectId("807f1f77bcf86cd799439306"),
        idProperty: propertyIds[2],
        dateSale: ISODate("2015-01-20T00:00:00Z"),
        name: "Construcción y Venta Inicial",
        value: 220000,
        tax: 22000,
        createdAt: ISODate("2015-01-20T08:00:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439307"),
        idProperty: propertyIds[2],
        dateSale: ISODate("2019-09-05T00:00:00Z"),
        name: "Herencia - Transferencia Familiar",
        value: 240000,
        tax: 12000,
        createdAt: ISODate("2019-09-05T12:30:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439308"),
        idProperty: propertyIds[2],
        dateSale: ISODate("2022-12-15T00:00:00Z"),
        name: "Venta a Familia Extensa",
        value: 275000,
        tax: 27500,
        createdAt: ISODate("2022-12-15T15:20:00Z")
    },

    // Penthouse de Lujo - Una sola transacción (nueva construcción)
    {
        _id: ObjectId("807f1f77bcf86cd799439309"),
        idProperty: propertyIds[3],
        dateSale: ISODate("2022-11-30T00:00:00Z"),
        name: "Venta Directa - Proyecto Premium",
        value: 750000,
        tax: 75000,
        createdAt: ISODate("2022-11-30T10:00:00Z")
    },

    // Duplex Acogedor - Transacciones frecuentes
    {
        _id: ObjectId("807f1f77bcf86cd799439310"),
        idProperty: propertyIds[4],
        dateSale: ISODate("2019-04-12T00:00:00Z"),
        name: "Compra Inicial - Inversor",
        value: 190000,
        tax: 19000,
        createdAt: ISODate("2019-04-12T09:30:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439311"),
        idProperty: propertyIds[4],
        dateSale: ISODate("2021-02-28T00:00:00Z"),
        name: "Reventa Rápida - Especulación",
        value: 205000,
        tax: 20500,
        createdAt: ISODate("2021-02-28T14:15:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439312"),
        idProperty: propertyIds[4],
        dateSale: ISODate("2023-06-10T00:00:00Z"),
        name: "Venta Definitiva - Familia",
        value: 220000,
        tax: 22000,
        createdAt: ISODate("2023-06-10T11:45:00Z")
    },

    // Villa Panorámica Montaña - Historial estable
    {
        _id: ObjectId("807f1f77bcf86cd799439313"),
        idProperty: propertyIds[5],
        dateSale: ISODate("2017-08-25T00:00:00Z"),
        name: "Venta Inicial - Constructor Local",
        value: 380000,
        tax: 38000,
        createdAt: ISODate("2017-08-25T13:20:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439314"),
        idProperty: propertyIds[5],
        dateSale: ISODate("2023-03-18T00:00:00Z"),
        name: "Segunda Venta - Retiro Montaña",
        value: 420000,
        tax: 42000,
        createdAt: ISODate("2023-03-18T16:00:00Z")
    },

    // Estudio Moderno - Propiedad joven
    {
        _id: ObjectId("807f1f77bcf86cd799439315"),
        idProperty: propertyIds[6],
        dateSale: ISODate("2021-12-05T00:00:00Z"),
        name: "Venta Inicial - Estudiante Graduado",
        value: 95000,
        tax: 9500,
        createdAt: ISODate("2021-12-05T10:30:00Z")
    },

    // Casa Colonial Restaurada - Historial histórico
    {
        _id: ObjectId("807f1f77bcf86cd799439316"),
        idProperty: propertyIds[7],
        dateSale: ISODate("2010-06-15T00:00:00Z"),
        name: "Compra para Restauración",
        value: 180000,
        tax: 18000,
        createdAt: ISODate("2010-06-15T09:00:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439317"),
        idProperty: propertyIds[7],
        dateSale: ISODate("2015-11-20T00:00:00Z"),
        name: "Venta Post-Restauración",
        value: 260000,
        tax: 26000,
        createdAt: ISODate("2015-11-20T14:45:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439318"),
        idProperty: propertyIds[7],
        dateSale: ISODate("2020-04-08T00:00:00Z"),
        name: "Venta a Coleccionista",
        value: 310000,
        tax: 31000,
        createdAt: ISODate("2020-04-08T11:30:00Z")
    },

    // Ático con Terraza - Revalorización
    {
        _id: ObjectId("807f1f77bcf86cd799439319"),
        idProperty: propertyIds[8],
        dateSale: ISODate("2020-02-14T00:00:00Z"),
        name: "Venta Inicial - Proyecto Nuevo",
        value: 250000,
        tax: 25000,
        createdAt: ISODate("2020-02-14T12:00:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439320"),
        idProperty: propertyIds[8],
        dateSale: ISODate("2023-09-22T00:00:00Z"),
        name: "Reventa - Apreciación Valor",
        value: 290000,
        tax: 29000,
        createdAt: ISODate("2023-09-22T15:20:00Z")
    },

    // Chalet Familiar - Historial familiar largo
    {
        _id: ObjectId("807f1f77bcf86cd799439321"),
        idProperty: propertyIds[9],
        dateSale: ISODate("2016-03-30T00:00:00Z"),
        name: "Compra Terreno y Construcción",
        value: 320000,
        tax: 32000,
        createdAt: ISODate("2016-03-30T08:45:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439322"),
        idProperty: propertyIds[9],
        dateSale: ISODate("2018-11-12T00:00:00Z"),
        name: "Venta por Traslado Laboral",
        value: 350000,
        tax: 35000,
        createdAt: ISODate("2018-11-12T13:15:00Z")
    },
    {
        _id: ObjectId("807f1f77bcf86cd799439323"),
        idProperty: propertyIds[9],
        dateSale: ISODate("2021-07-08T00:00:00Z"),
        name: "Compra Familia Numerosa",
        value: 380000,
        tax: 38000,
        createdAt: ISODate("2021-07-08T10:30:00Z")
    }
];

db.propertyTraces.insertMany(propertyTraces);


// Mostrar estadísticas
print("\n📊 ESTADÍSTICAS DE LA BASE DE DATOS:");
print("Total Owners: " + db.owners.countDocuments());
print("Total Properties: " + db.properties.countDocuments());
print("✅ " + propertyImages.length + " imágenes de propiedades insertadas");
print("✅ " + propertyTraces.length + " trazas de propiedades insertadas");

print("\n🎉 Base de datos poblada exitosamente!");