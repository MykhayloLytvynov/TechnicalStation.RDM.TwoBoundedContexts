using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Contract.Inventory;

namespace TechnicalStation.Core.Infrastructure.Inventory
{
    namespace TechnicalStation.Core.Infrastructure.Inventory
    {
        public class InventoryServiceClientStub : IInventoryServiceClient
        {
            private readonly bool _alwaysSucceed;
            private readonly decimal _defaultUnitCost;

            public InventoryServiceClientStub(bool alwaysSucceed = true, decimal defaultUnitCost = 25.99m)
            {
                _alwaysSucceed = alwaysSucceed;
                _defaultUnitCost = defaultUnitCost;
            }

            public Task<List<StockLevelAvailabilityDto>> GetAvailableStockLevelsAsync(int partId)
            {
                // Return simulated data for UI development
                var stockLevels = new List<StockLevelAvailabilityDto>
            {
                new StockLevelAvailabilityDto
                {
                    StockLevelId = 1,
                    PartId = partId,
                    PartSku = $"PART-{partId}",
                    PartName = $"Simulated Part {partId}",
                    BatchNumber = "BATCH-001",
                    ExpiryDate = DateTime.UtcNow.AddYears(1),
                    LocationName = "Main Warehouse",
                    AvailableToReserve = 50,
                    UnitCost = _defaultUnitCost
                },
                new StockLevelAvailabilityDto
                {
                    StockLevelId = 2,
                    PartId = partId,
                    PartSku = $"PART-{partId}",
                    PartName = $"Simulated Part {partId}",
                    BatchNumber = "BATCH-002",
                    ExpiryDate = DateTime.UtcNow.AddYears(1),
                    LocationName = "Service Bay A",
                    AvailableToReserve = 25,
                    UnitCost = _defaultUnitCost * 1.1m
                }
            };

                return Task.FromResult(stockLevels);
            }

            public Task<ReservationResultDto> ReserveFromStockLevelAsync(ReserveFromStockLevelRequest request)
            {
                if (!_alwaysSucceed)
                {
                    // Simulate random failures (20% chance)
                    var random = new Random();
                    if (random.Next(100) < 20)
                    {
                        var failureResult = new ReservationResultDto
                        {
                            Success = false,
                            StockLevelId = request.StockLevelId,
                            ErrorMessage = "Simulated inventory reservation failure"
                        };
                        return Task.FromResult(failureResult);
                    }
                }

                var result = new ReservationResultDto
                {
                    Success = true,
                    StockLevelId = request.StockLevelId,
                    ReservedQuantity = request.Quantity,
                    NewAvailableQuantity = 100, // Simulated value
                    ReservedUntil = request.ReservedUntil,
                    UnitCost = _defaultUnitCost
                };

                return Task.FromResult(result);
            }

            public Task<ConsumptionResultDto> ConsumeFromStockLevelAsync(ConsumeFromStockLevelRequest request)
            {
                if (!_alwaysSucceed)
                {
                    // Simulate random failures (10% chance)
                    var random = new Random();
                    if (random.Next(100) < 10)
                    {
                        var failureResult = new ConsumptionResultDto
                        {
                            Success = false,
                            StockLevelId = request.StockLevelId,
                            ErrorMessage = "Simulated consumption failure"
                        };
                        return Task.FromResult(failureResult);
                    }
                }

                var result = new ConsumptionResultDto
                {
                    Success = true,
                    StockLevelId = request.StockLevelId,
                    ConsumedQuantity = request.Quantity,
                    NewAvailableQuantity = 80, // Simulated value
                    UnitCost = _defaultUnitCost
                };

                return Task.FromResult(result);
            }
        }
    }
}
