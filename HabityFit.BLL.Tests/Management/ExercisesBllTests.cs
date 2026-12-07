using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using HabityFit.BLL._0.Common;
using HabityFit.BLL._04.ExercisesManagement;
using HabityFit.BLL._04.ExercisesManagement.Dto;
using HabityFit.DAL._1.Entity;
using HabityFit.DAL._2.Context;

namespace HabityFit.BLL.Tests.Management
{
    public class ExercisesBllTests
    {
        private static HabityFitDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<HabityFitDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new HabityFitDbContext(options);
        }

        public ExercisesBllTests()
        {
            var config = new MapperConfiguration(
                cfg => cfg.AddProfile<MappingProfile>(),
                Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
            _mapper = config.CreateMapper();
        }

        private readonly IMapper _mapper;

        #region SyncExercise
        [Fact]
        public async Task SyncExercise_WhenPositionProvided_PersistsPosition()
        {
            //---------------------------------------------------------------------------------------------------------------- Arrange
            await using var context = CreateInMemoryContext();
            var exercisesBll = new ExercisesBll(context, _mapper);
            var dto = new ExercisesDto
            {
                Id = Guid.NewGuid(),
                Name = "Squat",
                Position = "Standing",
                UpdatedAt = DateTime.UtcNow
            };
            //---------------------------------------------------------------------------------------------------------------- Act
            var result = await exercisesBll.SyncExercise(dto);
            //---------------------------------------------------------------------------------------------------------------- Assert
            result.Should().BeTrue();
            var persisted = await context.Exercises.SingleAsync();
            persisted.Position.Should().Be("Standing");
        }

        [Fact]
        public async Task SyncExercise_WhenPositionIsNull_PersistsNull()
        {
            //---------------------------------------------------------------------------------------------------------------- Arrange
            await using var context = CreateInMemoryContext();
            var exercisesBll = new ExercisesBll(context, _mapper);
            var dto = new ExercisesDto
            {
                Id = Guid.NewGuid(),
                Name = "Squat",
                Position = null,
                UpdatedAt = DateTime.UtcNow
            };
            //---------------------------------------------------------------------------------------------------------------- Act
            var result = await exercisesBll.SyncExercise(dto);
            //---------------------------------------------------------------------------------------------------------------- Assert
            result.Should().BeTrue();
            var persisted = await context.Exercises.SingleAsync();
            persisted.Position.Should().BeNull();
        }

        [Fact]
        public async Task SyncExercise_WhenExistingExerciseHasNewPosition_UpdatesPosition()
        {
            //---------------------------------------------------------------------------------------------------------------- Arrange
            await using var context = CreateInMemoryContext();
            var existingId = Guid.NewGuid();
            context.Exercises.Add(new Exercise
            {
                Id = existingId,
                Name = "Squat",
                Position = "Standing",
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            });
            await context.SaveChangesAsync();

            var exercisesBll = new ExercisesBll(context, _mapper);
            var dto = new ExercisesDto
            {
                Id = existingId,
                Name = "Squat",
                Position = "Seated",
                UpdatedAt = DateTime.UtcNow
            };
            //---------------------------------------------------------------------------------------------------------------- Act
            var result = await exercisesBll.SyncExercise(dto);
            //---------------------------------------------------------------------------------------------------------------- Assert
            result.Should().BeTrue();
            var persisted = await context.Exercises.SingleAsync();
            persisted.Position.Should().Be("Seated");
        }
        #endregion
    }
}
