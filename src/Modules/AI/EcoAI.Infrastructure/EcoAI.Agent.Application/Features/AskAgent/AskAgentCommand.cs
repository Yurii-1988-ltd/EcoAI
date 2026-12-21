

using EcoAI.Shared.CQRS;

namespace EcoAI.Agent.Application.Features.AskAgent;

public sealed record AskAgentCommand(string UserMessage):  ICommand<string>;
