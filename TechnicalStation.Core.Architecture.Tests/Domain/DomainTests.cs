using System.Reflection;
using Common.Domain.Entity;
using Common.Domain.Events;
using Common.Domain.Rules;
using NetArchTest.Rules;
using NUnit.Framework;
using TechnicalStation.Core.Architecture.Tests.Base;

namespace TechnicalStation.Core.Architecture.Tests.Domain
{
    public class DomainTests : TestBase
    { 
        [Test]
        public void DomainEvent_Should_Be_Immutable()
        {
            var types = Types.InAssembly(DomainAssembly)
                .That()
                .Inherit(typeof(DomainEventBase))
                .Or()
                .ImplementInterface(typeof(IDomainEvent))
                .GetTypes();

            AssertAreImmutable(types);
        }

        [Test]
        public void Entity_Cannot_Have_Reference_To_Other_AggregateRoot()
        {
            var entityTypes = Types.InAssembly(DomainAssembly)
            .That()
                .Inherit(typeof(EntityBase)).GetTypes();

            var aggregateRoots = Types.InAssembly(DomainAssembly)
                .That().ImplementInterface(typeof(IAggregateRoot)).GetTypes().ToList();

            const BindingFlags bindingFlags = BindingFlags.DeclaredOnly |
                                              BindingFlags.NonPublic |
                                              BindingFlags.Instance;

            List<Type> failingTypes = new List<Type>();
            foreach (var type in entityTypes)
            {
                var fields = type.GetFields(bindingFlags);

                foreach (var field in fields)
                {
                    if (aggregateRoots.Contains(field.FieldType) ||
                        field.FieldType.GenericTypeArguments.Any(x => aggregateRoots.Contains(x)))
                    {
                        failingTypes.Add(type);
                        break;
                    }
                }

                var properties = type.GetProperties(bindingFlags);
                foreach (var property in properties)
                {
                    if (aggregateRoots.Contains(property.PropertyType) ||
                        property.PropertyType.GenericTypeArguments.Any(x => aggregateRoots.Contains(x)))
                    {
                        failingTypes.Add(type);
                        break;
                    }
                }
            }

            AssertFailingTypes(failingTypes);
        }

        [Test]
        public void DomainEvent_Should_Have_DomainEventPostfix()
        {
            var result = Types.InAssembly(DomainAssembly)
                .That()
                .Inherit(typeof(DomainEventBase))
                .Or()
                .ImplementInterface(typeof(IDomainEvent))
                .Should().HaveNameEndingWith("DomainEvent")
                .GetResult();

            AssertArchTestResult(result);
        }

        [Test]
        public void BusinessRule_Should_Have_RulePostfix()
        {
            var result = Types.InAssembly(DomainAssembly)
                .That()
                .ImplementInterface(typeof(IRule))
                .Should().HaveNameEndingWith("Rule")
                .GetResult();

            AssertArchTestResult(result);
        }

        //public void FindMethods()
        //{
        //    // get component model & Visual Studio Roslyn workspace
        //    //var componentModel = await Package.GetServiceAsync<SComponentModel, IComponentModel>();
        //    string solutionPath = @"C:\XTS\src\TechnicalStation\TechnicalStation.sln";
        //    var workspace = MSBuildWorkspace.Create();

        //    var solution = workspace.OpenSolutionAsync(solutionPath).Result;

        //    //var componentModel = (IComponentModel)Package.GetGlobalService(typeof(SComponentModel));
        //    //var workspace = componentModel.GetService<VisualStudioWorkspace>(); // requires "Microsoft.VisualStudio.LanguageServices" nuget package
            
        //    foreach (var project in solution.Projects)
        //    {
        //        foreach (var document in project.Documents)
        //        {
        //            Console.WriteLine(project.Name + "\t\t\t" + document.Name);
        //        }
        //    }

        //    // enum all the projects
        //    //foreach (var project in workspace.CurrentSolution.Projects)
        //    //{
        //    //    // enum all the documents in the project
        //    //    foreach (var doc in project.Documents)
        //    //    {
        //    //        // get the semantic model & syntax tree root
        //    //        var model = await doc.GetSemanticModelAsync();
        //    //        var root = await model.SyntaxTree.GetRootAsync();

        //    //        // find a class named "TestBase"
        //    //        // ClassDeclarationSyntax etc. requires "Microsoft.CodeAnalysis.CSharp.Workspaces" nuget package
        //    //        var myClass = root.DescendantNodes()
        //    //            .OfType<ClassDeclarationSyntax>()
        //    //            .FirstOrDefault(c => c.Identifier.Text == "TestBase");

        //    //        if (myClass != null)
        //    //        {
        //    //            // find a method named "AddItem"
        //    //            var myMethod = myClass.Members.Where(m => m.Kind() == SyntaxKind.MethodDeclaration)
        //    //                .OfType<MethodDeclarationSyntax>()
        //    //                .FirstOrDefault(m => m.Identifier.Text == "AddItem");

        //    //            if (myMethod != null)
        //    //            {
        //    //                // get the list of method parameters
        //    //                var parameters = myMethod.ParameterList.Parameters;
        //    //              //  ...

        //    //                // get the start line for the method declaration
        //    //                var lineSpan = model.SyntaxTree.GetLineSpan(myMethod.Span);
        //    //                int startLine = lineSpan.StartLinePosition.Line;
        //    //               // ...
        //    //            }
        //    //        }
        //    //    }
        //    //}
        //}
    }
}
