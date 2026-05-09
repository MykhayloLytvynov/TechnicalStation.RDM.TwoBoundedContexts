using Buildalyzer;
using Buildalyzer.Workspaces;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using System.Reflection;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        string domainPath = @"C:\XTS\src\TechnicalStation\TechnicalStation.Core.Domain\TechnicalStation.Core.Domain.csproj";
        string applicationPath = @"C:\XTS\src\TechnicalStation\TechnicalStation.Core.Application\TechnicalStation.Core.Application.csproj";
        string testsPath = @"C:\XTS\src\TechnicalStation\TechnicalStation.Core.IntegrationTests\TechnicalStation.Core.IntegrationTests.csproj";

        AnalyzerManager manager = new AnalyzerManager();
        IProjectAnalyzer domainAnalyzer = manager.GetProject(domainPath);
        IProjectAnalyzer applicationAnalyzer = manager.GetProject(applicationPath);
        IProjectAnalyzer testsAnalyzer = manager.GetProject(testsPath);

        AdhocWorkspace workspace = new AdhocWorkspace();

        Project domainProject = domainAnalyzer.AddToWorkspace(workspace);
        Project applicationProject = applicationAnalyzer.AddToWorkspace(workspace);
        Project testsProject = testsAnalyzer.AddToWorkspace(workspace);

        Solution solution = workspace.CurrentSolution;

        List<IMethodSymbol> parameterlessConstructorCollection = new List<IMethodSymbol>();

        foreach (var document in domainProject.Documents)
        {
            // get the semantic model & syntax tree root
            var model = document.GetSemanticModelAsync().Result;
            var root = model.SyntaxTree.GetRootAsync().Result;

            var myClass = root.DescendantNodes()
                .OfType<ClassDeclarationSyntax>().FirstOrDefault();

            // https://joshvarty.com/2014/10/30/learn-roslyn-now-part-7-introducing-the-semantic-model/
            if (myClass != null)
            {
                var classSymbol = model.GetDeclaredSymbol(myClass) as ITypeSymbol;
                var baseTypeName = classSymbol.BaseType.Name;
                var interfaces = classSymbol.Interfaces;
                
                if (baseTypeName.Equals("EntityBase"))
                {
                    Console.WriteLine($"-------------------------------------------------------------");
                    StringBuilder sb = new StringBuilder(classSymbol.Name + "\t : ");
                    foreach(var interfaceSymbol in interfaces)
                    {
                        sb.Append(interfaceSymbol.Name + " ");
                    }

                    Console.WriteLine(sb.ToString());
                }

                // list all public methods
                if (baseTypeName.Equals("EntityBase"))
                {
                   // StringBuilder sb = new StringBuilder(classSymbol.Name + "\t : ");
                    var myMethods = myClass.Members.Where(m => m.Kind() == SyntaxKind.MethodDeclaration)
                        .OfType<MethodDeclarationSyntax>().Where(method =>
                        method.Modifiers.Where(modifier => modifier.Kind() == SyntaxKind.PublicKeyword).Any());

                    Console.WriteLine($"-------------------------------------------------------------");
                    Console.WriteLine($"Public methods of the {classSymbol.Name} class");
                    foreach (var methodDescription in myMethods)
                    {
                        var methodSymbol = model.GetDeclaredSymbol(methodDescription) as IMethodSymbol;
                        //var references = methodSymbol.DeclaringSyntaxReferences;

                        //+ string.Join(",", references.Select(r=>r.GetSyntax().
                        Console.WriteLine(methodSymbol.Name );
                    }
                }

                // list all the constructors
                if (baseTypeName.Equals("EntityBase"))
                {
                    var myMethods = myClass.Members.Where(m => m.Kind() == SyntaxKind.ConstructorDeclaration)
                        .OfType<ConstructorDeclarationSyntax>().Where(method =>
                            method.Modifiers.Where(modifier => modifier.Kind() == SyntaxKind.PublicKeyword).Any());

                    Console.WriteLine($"-------------------------------------------------------------");
                    Console.WriteLine($"Public constructors of the {classSymbol.Name} class");
                    foreach (var methodDescription in myMethods)
                    {
                        var methodSymbol = model.GetDeclaredSymbol(methodDescription) as IMethodSymbol;

                        if(methodSymbol.Parameters.Length == 0)
                        {
                            parameterlessConstructorCollection.Add(methodSymbol);
                        }

                        Console.WriteLine($"{methodSymbol.Name} ( {string.Join(",", methodSymbol.Parameters.Select(s=> s.Type.Name +" " + s.Name))} )");
                    }
                }
            }
        }

        Console.WriteLine($"-------------------Found references---------------------");
        // Print parameterless constructors
        foreach (var constructor in parameterlessConstructorCollection)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"-------------------------------------------------------------");
            sb.AppendLine($"{constructor.ContainingType.Name} ( {string.Join(",", constructor.Parameters.Select(s => s.Type.Name + " " + s.Name))} )");

            IEnumerable<ReferenceLocation>  collection = FindAllMethodReferences(constructor, solution);

            foreach(var reference in collection)
            {
                sb.AppendLine($"{reference.Document.Project.Name} {reference.Document.Name} {reference.Location.GetLineSpan().StartLinePosition}");
            }

            Console.WriteLine(sb.ToString());
        }

        Console.ReadKey();
    }

    public static IMethodSymbol FindMethodSymbol(string methodName, Project project)
    {
        IMethodSymbol methodSymbol = null;
        bool found = false;

        foreach (var document in project.Documents)
        {
            var model = document.GetSemanticModelAsync().Result;

            var methodInvocation = document.GetSyntaxRootAsync().Result;

            try
            {
                var nodes = methodInvocation.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(x => x.Expression.ToString().Contains(methodName));
                foreach (var node in nodes)
                {
                    if (node == null) continue;

                    var member = node?.Expression as MemberAccessExpressionSyntax;
                    if (member == null)
                        continue;

                    var name = member?.Name?.ToString();
                    //if (name.IsEmpty()) continue;
                    if (name != methodName) continue;

                    methodSymbol = model.GetSymbolInfo(node).Symbol as IMethodSymbol;
                    found = true;
                    break;
                }
            }
            catch (Exception exp)
            {
                // Swallow the exception of type cast. 
                // Could be avoided by a better filtering on above linq.
                continue;
            }
        }

        return methodSymbol;
    }

    public static IEnumerable<ReferenceLocation> FindAllMethodReferences(IMethodSymbol methodSymbol, Solution solution)
    {
        var result = new List<ReferenceLocation>();
        var refrences = SymbolFinder.FindReferencesAsync(methodSymbol, solution).Result;

        foreach (var reference in refrences)
        {
            foreach (var location in reference.Locations)
            {
                result.Add(location);
            }
        }
        return result;
    }
}
