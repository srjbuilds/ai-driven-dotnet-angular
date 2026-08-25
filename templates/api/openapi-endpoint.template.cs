// TEMPLATE — copy into your *Endpoints.cs file.
// See .claude/skills/openapi/SKILL.md and .claude/skills/minimal-api/SKILL.md.

group.MapPost("/replace-with-path", ReplaceWithHandlerMethod)
     .WithName("ReplaceWithOperationName")
     .WithSummary("Replace with a one-line summary")
     .WithDescription("Replace with a fuller description of what this endpoint does, " +
                       "including any non-obvious business rules.")
     .Produces<ReplaceWithResponseDto>(StatusCodes.Status201Created)
     .ProducesValidationProblem()
     .ProducesProblem(StatusCodes.Status404NotFound);
