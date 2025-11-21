// Script para crear la base de datos y colecciones
// Ejecutar: mongosh setup-database.js



// Crear colección de Owners
db.createCollection("owners");
db.owners.createIndex({ "name": 1 });

// Crear colección de Properties  
db.createCollection("properties");
db.properties.createIndex({ "name": "text", "address": "text" });
db.properties.createIndex({ "price": 1 });
db.properties.createIndex({ "idOwner": 1 });


// Crear colección de PropertyImages
db.createCollection("propertyImages");
db.propertyImages.createIndex({ "idProperty": 1 });
db.propertyImages.createIndex({ "idProperty": 1, "enabled": 1 });
db.propertyImages.createIndex({ "order": 1 });


// Crear colección de PropertyTraces
db.createCollection("propertyTraces");
db.propertyTraces.createIndex({ "idProperty": 1 });
db.propertyTraces.createIndex({ "dateSale": -1 });
db.propertyTraces.createIndex({ "name": "text" });

print("✅ Base de datos y colecciones creadas exitosamente");