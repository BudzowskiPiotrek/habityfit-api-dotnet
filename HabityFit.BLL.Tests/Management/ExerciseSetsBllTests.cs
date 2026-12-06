using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using HabityFit.BLL._0.Common;
using HabityFit.BLL._11.ExerciseSetsManagement;
using HabityFit.BLL._11.ExerciseSetsManagement.Dto;
using HabityFit.DAL._2.Context;

namespace HabityFit.BLL.Tests.Management
{
    public class ExerciseSetsBllTests
    {
        private static HabityFitDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<HabityFitDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new HabityFitDbContext(options);
        }

        public ExerciseSetsBllTests()
        {
            var config = new MapperConfiguration(
                cfg => cfg.AddProfile<MappingProfile>(),
                Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
            _mapper = config.CreateMapper();
        }

        private readonly IMapper _mapper;

        #region SyncExerciseSet
        [Fact]
        public async Task SyncExerciseSet_WhenCompletedProvided_PersistsCompleted()
        {
            //---------------------------------------------------------------------------------------------------------------- Arrange
            await using var context = CreateInMemoryContext();
            var exerciseSetsBll = new ExerciseSetsBll(context, _mapper);
            var dto = new ExerciseSetsDto
            {
                Id = Guid.NewGuid(),
                WorkoutExerciseId = Guid.NewGuid(),
                SetNumber = 1,
                Reps = 10,
                Weight = 50,
                Rpe = 8,
                Completed = true,
                UpdatedAt = DateTime.UtcNow
            };
            //---------------------------------------------------------------------------------------------------------------- Act
            var result = await exerciseSetsBll.SyncExerciseSet(dto);
            //---------------------------------------------------------------------------------------------------------------- Assert
            result.Should().BeTrue();
            var persisted = await context.ExerciseSets.SingleAsync();
            persisted.Completed.Should().BeTrue();
        }

        [Fact]
        public async Task SyncExerciseSet_WhenCompletedNotProvided_PersistsFalse()
        {
            //---------------------------------------------------------------------------------------------------------------- Arrange
            await using var context = CreateInMemoryContext();
            var exerciseSetsBll = new ExerciseSetsBll(context, _mapper);
            var dto = new ExerciseSetsDto
            {
                Id = Guid.NewGuid(),
                WorkoutExerciseId = Guid.NewGuid(),
                SetNumber = 1,
                Reps = 10,
                Completed = null,
                UpdatedAt = DateTime.UtcNow
            };
            //---------------------------------------------------------------------------------------------------------------- Act
            var result = await exerciseSetsBll.SyncExerciseSet(dto);
            //---------------------------------------------------------------------------------------------------------------- Assert
            result.Should().BeTrue();
            var persisted = await context.ExerciseSets.SingleAsync();
            persisted.Completed.Should().BeFalse();
        }
        #endregion
    }
}
