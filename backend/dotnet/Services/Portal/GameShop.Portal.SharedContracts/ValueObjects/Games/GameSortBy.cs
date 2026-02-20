namespace GameShop.Portal.SharedContracts.ValueObjects;

/// <summary>
/// Критерии сортировки Каталога Игр.
/// Где используется: Главная страница (вкладки), Страница "Каталог".
/// </summary>
public enum GameSortBy
{
    /// <summary>По дате выхода. Для вкладки "Новинки" и "Предзаказы".</summary>
    ReleaseDate = 1,
    
    /// <summary>По цене. Для фильтров в каталоге.</summary>
    Price = 2,
    
    /// <summary>По популярности (продажи/просмотры). Для вкладки "Лидеры продаж".</summary>
    Popularity = 3,
    
    /// <summary>По размеру скидки. Для охотников за выгодой.</summary>
    Discount = 4,
    
    /// <summary>По алфавиту.</summary>
    Name = 5,
    
    /// <summary>По рейтингу (средняя оценка).</summary>
    Rating = 6 
}