using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.AI.Models;

/// <summary>Veri setindeki tek bir etiketli örnek (CSV satırı). Değiştirilemez (immutable) record.</summary>
/// <param name="Description">Ham (ön işlenmemiş) arıza açıklaması.</param>
/// <param name="Category">Doğru kategori.</param>
/// <param name="Priority">Doğru öncelik.</param>
public sealed record LabeledRequest(string Description, RequestCategory Category, RequestPriority Priority);
