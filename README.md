# GameShop - online game keys store


### Веб-приложение для продажи цифровых ключей игр. Проект реализован как pet-project для обучения навыков на .NET.

---
### **Стек** 

- .NET 9 (ASP.NET Core Web API)

- PostgreSQL

- Redis (кэширование)

- Centrifugo (real-time уведомления)

- Steam OAuth (аутентификация)

- Docker (локальный запуск)
---
### **Архитектура** 

Проект построен как модульный монолит с разделением на слои:

- WebApi — HTTP API

- BLL — бизнес-логика

- DAL — доступ к данным

- Contracts — DTO

- Shared — общие компоненты

---
