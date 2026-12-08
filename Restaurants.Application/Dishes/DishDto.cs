using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Dishes;

public  record DishDto(
    Guid Id, string Name, string Description, decimal Price, int? KiloCalories);
