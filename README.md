# CooperativeProcurement — Система управления корпоративными закупками

![.NET Build](https://github.com)

Учебный проект по курсу «Технологии разработки программного обеспечения» (Лабораторные работы №1–6).

## Архитектура решения
Проект построен по принципам чистой архитектуры и разделён на независимые слои:
* **`CooperativeProcurement.Core`** — доменные модели (`PurchaseOrder`, `OrderItem`), интерфейсы репозиториев и бизнес-логика (`PurchaseOrderService`).
* **`CooperativeProcurement.Infrastructure`** — реализация хранения данных (`JsonPurchaseOrderRepository`).
* **`CooperativeProcurement.WebAPI`** — REST API контроллеры и документация Swagger.
* **`CooperativeProcurement.Analyzers`** — консольное приложение на базе Roslyn для статического и семантического анализа кода и XML-документации.
* **`CooperativeProcurement.Tests`** — модульные тесты (xUnit, Moq, FluentAssertions).

## Запуск проекта
1. Клонировать репозиторий:
   ```bash
   git clone https://github.com
   ```
2. Запустить WebAPI:
   ```bash
   dotnet run --project CooperativeProcurement.WebAPI
   ```
3. Открыть Swagger UI в браузере по адресу: `http://localhost:5000/swagger`

## Запуск модульных тестов
```bash
dotnet test
```

## Автор
* **ФИО:** Михеев Даниил Евгеньевич
* **Группа:** ис-61
