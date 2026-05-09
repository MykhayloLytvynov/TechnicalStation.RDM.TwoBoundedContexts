using Common.Application.Configuration.Commands;
using Common.Domain.Validator;
using NetArchTest.Rules;
using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Architecture.Tests.Base;

namespace TechnicalStation.Core.Architecture.Tests.Application
{
    public class ApplicationTests : TestBase
    {
        [Test]
        public void Command_Should_Be_Immutable()
        {
            var types = Types.InAssembly(ApplicationAssembly)
                .That()
                .Inherit(typeof(CommandBase))
                .Or()
                .ImplementInterface(typeof(ICommand))
                .Or()
                .ImplementInterface(typeof(ICommand<>))
                .GetTypes();

            AssertAreImmutable(types);
        }

        [Test]
        public void CommandHandler_Should_Have_Name_EndingWith_CommandHandler()
        {
            var result = Types.InAssembly(ApplicationAssembly)
                .That().AreNotAbstract().And()
                .Inherit(typeof(CommandHandlerBase<,>))
                .Should()
                .HaveNameEndingWith("CommandHandler").GetResult();

            AssertArchTestResult(result);

            result = Types.InAssembly(ApplicationAssembly)
                .That().AreNotAbstract().And()
                .Inherit(typeof(CommandHandlerBase<,,>))
                .Should()
                .HaveNameEndingWith("CommandHandler").GetResult();

            AssertArchTestResult(result);
        }

        [Test]
        public void Validator_Should_Have_Name_EndingWith_Validator()
        {
            var result = Types.InAssembly(ApplicationAssembly)
                .That()
                .ImplementInterface(typeof(IValidator<>))
                .Should()
                .HaveNameEndingWith("Validator")
                .And()
                .ResideInNamespaceStartingWith("TechnicalStation.Core.Application").GetResult();

            AssertArchTestResult(result);
        }
    }
}
