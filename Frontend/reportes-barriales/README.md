# Reporta Tarija

Frontend de reportes ciudadanos hecho con React, TypeScript y Vite. La interfaz sigue una estructura atómica y usa React Leaflet con tiles de OpenStreetMap.

## Iniciar en desarrollo

1. Inicia PostgreSQL y aplica las migraciones desde la raíz del repositorio:

```powershell
dotnet ef database update --project Backend/ReportesBarriales --startup-project Backend/ReportesBarriales
```

2. En `Backend/ReportesBarriales`, inicia la API en `http://localhost:5166`.
3. Copia `.env.example` a `.env.local` si necesitas cambiar el destino del backend.
4. Ejecuta:

```powershell
npm install
npm run dev
```

Vite reenvía las rutas `/api/*` al backend. Cambia `VITE_BACKEND_URL` si la API usa otra dirección. Para un backend publicado en otro origen, define `VITE_API_BASE_URL` con su URL pública.

## Integraciones de mapas

- Mapa: React Leaflet y tiles de OpenStreetMap.
- Búsqueda: Photon, con espera de 400 ms mientras se escribe.
- Dirección del pin: Nominatim Reverse al seleccionar o mover el pin.
- OpenFreeMap se comprobó como alternativa de tiles.

## Cuentas y barrio piloto

- La primera cuenta de presidente se registra con el código inicial `admin`. Es de un solo uso.
- La primera cuenta de personal técnico municipal se registra con el código inicial `alcaldia`. También es de un solo uso.
- El presidente aprueba o rechaza solicitudes vecinales desde **Gestión**. Después, el vecino debe volver a iniciar sesión para actualizar su estado.
- El administrador puede generar invitaciones presidenciales aleatorias desde **Gestión**; vencen a los siete días y solo se usan una vez.
- El barrio piloto todavía no tiene polígono oficial. El formulario lo indica y el backend no inventa un límite geográfico.
- Las fotos se guardan en `Backend/ReportesBarriales/wwwroot/evidencias`; en producción conviene cambiar esta carpeta local por almacenamiento persistente.

Los reportes, votos, estados, estadísticas y seguimiento se leen de la API. La página muestra un estado vacío si todavía no hay reportes.
