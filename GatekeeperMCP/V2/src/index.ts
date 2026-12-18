#!/usr/bin/env node

import { Server } from '@modelcontextprotocol/sdk/server/index.js';
import { StreamableHTTPServerTransport } from '@modelcontextprotocol/sdk/server/streamableHttp.js';
import {
  CallToolRequestSchema,
  ListToolsRequestSchema,
  Tool
} from '@modelcontextprotocol/sdk/types.js';
import axios, { AxiosInstance, AxiosError } from 'axios';
import { createServer, IncomingMessage, ServerResponse } from 'node:http';
import * as fs from 'fs';
import * as path from 'path';
import { fileURLToPath } from 'url';

// Config types
interface HttpConfig {
  host: string;
  port: number;
  path: string;
}

interface Config {
  baseUrl: string;
  apiKey?: string;
  username?: string;
  password?: string;
  domains: {
    default: string;
  };
  server: {
    name: string;
    description: string;
    version: string;
    maxRetries: number;
    timeout: number;
  };
  http: HttpConfig;
}

const parseConfValue = (rawValue: string): string | number | boolean => {
  const value = rawValue.trim();
  if (/^-?\d+$/.test(value)) {
    return Number(value);
  }
  if (value.toLowerCase() === 'true') {
    return true;
  }
  if (value.toLowerCase() === 'false') {
    return false;
  }
  return value;
};

const setNestedProperty = (target: Record<string, any>, keyPath: string, value: string | number | boolean): void => {
  const segments = keyPath.split('.').map((segment) => segment.trim()).filter(Boolean);
  if (segments.length === 0) {
    return;
  }

  let current: Record<string, any> = target;
  for (let i = 0; i < segments.length - 1; i += 1) {
    const segment = segments[i];
    if (typeof current[segment] !== 'object' || current[segment] === null) {
      current[segment] = {};
    }
    current = current[segment] as Record<string, any>;
  }

  current[segments[segments.length - 1]] = value;
};

const loadConfigFromConf = (confPath: string): Partial<Config> => {
  const content = fs.readFileSync(confPath, 'utf-8');
  const parsed: Record<string, any> = {};

  for (const line of content.split(/\r?\n/)) {
    const trimmed = line.trim();
    if (!trimmed || trimmed.startsWith('#') || trimmed.startsWith(';')) {
      continue;
    }

    const separatorIndex = trimmed.indexOf('=');
    if (separatorIndex <= 0) {
      continue;
    }

    const key = trimmed.slice(0, separatorIndex).trim();
    const value = trimmed.slice(separatorIndex + 1).trim();
    setNestedProperty(parsed, key, parseConfValue(value));
  }

  return parsed as Partial<Config>;
};

// Load configuration
const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);
const projectRoot = path.join(__dirname, '..');
const confPath = path.join(projectRoot, 'configuration.conf');
const configPath = path.join(projectRoot, 'config.json');

let rawConfig: Partial<Config>;

if (fs.existsSync(confPath)) {
  rawConfig = loadConfigFromConf(confPath);
} else {
  rawConfig = JSON.parse(fs.readFileSync(configPath, 'utf-8')) as Partial<Config>;
}

if (!rawConfig.baseUrl) {
  throw new Error('config.json is missing baseUrl');
}

const config: Config = {
  baseUrl: rawConfig.baseUrl,
  apiKey: rawConfig.apiKey,
  username: rawConfig.username,
  password: rawConfig.password,
  domains: {
    default: rawConfig.domains?.default ?? 'AAD'
  },
  server: {
    name: rawConfig.server?.name ?? 'CAST Dashboards MCP Server',
    description: rawConfig.server?.description ?? 'Provides access to CAST Dashboards REST API',
    version: rawConfig.server?.version ?? '1.0.0',
    maxRetries: rawConfig.server?.maxRetries ?? 3,
    timeout: rawConfig.server?.timeout ?? 30000
  },
  http: {
    host: rawConfig.http?.host ?? '127.0.0.1',
    port: rawConfig.http?.port ?? 3100,
    path: rawConfig.http?.path ?? '/mcp'
  }
};

const logDir = path.join(process.cwd(), 'log');
fs.mkdirSync(logDir, { recursive: true });
const logFilePath = path.join(logDir, 'server.log');

const writeLog = (level: 'INFO' | 'WARN' | 'ERROR', message: string, error?: unknown): void => {
  const timestamp = new Date().toISOString();
  const errorMessage = error instanceof Error ? ` | ${error.stack ?? error.message}` : '';
  const line = `[${timestamp}] [${level}] ${message}${errorMessage}`;
  fs.appendFileSync(logFilePath, `${line}\n`, 'utf-8');

  if (level === 'ERROR') {
    console.error(line);
  } else {
    console.log(line);
  }
};

// Create Axios instance with authentication
const createApiClient = (): AxiosInstance => {
  const headers: Record<string, string> = {
    'Accept': 'application/json',
    'Content-Type': 'application/json'
  };

  if (config.apiKey) {
    headers['X-API-Key'] = config.apiKey;
  }

  const axiosConfig: any = {
    baseURL: config.baseUrl,
    timeout: config.server.timeout,
    headers
  };

  if (config.username && config.password) {
    axiosConfig.auth = {
      username: config.username,
      password: config.password
    };
  }

  return axios.create(axiosConfig);
};

const apiClient = createApiClient();

// MCP Server setup
const server = new Server(
  {
    name: config.server.name,
    version: config.server.version,
  },
  {
    capabilities: {
      tools: {},
    },
  }
);

// Helper function to handle API errors
const handleApiError = (error: any): string => {
  if (axios.isAxiosError(error)) {
    const axiosError = error as AxiosError;
    if (axiosError.response) {
      return `API Error ${axiosError.response.status}: ${JSON.stringify(axiosError.response.data)}`;
    } else if (axiosError.request) {
      return `Network Error: No response received from ${config.baseUrl}`;
    }
  }
  return `Error: ${error.message || 'Unknown error occurred'}`;
};

// Define all available tools based on CAST Dashboards API
const tools: Tool[] = [
  // ==================== Domain & Application Structure ====================
  {
    name: 'list_domains',
    description: 'Get all available domains (databases) in the CAST Dashboards instance',
    inputSchema: {
      type: 'object',
      properties: {},
      required: []
    }
  },
  {
    name: 'get_domain_info',
    description: 'Get detailed information about a specific domain including applications, systems, and configuration',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name (e.g., AAD, AED)'
        }
      },
      required: ['domain']
    }
  },
  {
    name: 'list_applications',
    description: 'List all applications in a domain',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        }
      },
      required: ['domain']
    }
  },
  {
    name: 'get_application',
    description: 'Get detailed information about a specific application',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Application ID'
        }
      },
      required: ['domain', 'applicationId']
    }
  },
  {
    name: 'list_snapshots',
    description: 'List all snapshots (analysis points) for an application',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Application ID'
        }
      },
      required: ['domain', 'applicationId']
    }
  },
  {
    name: 'get_snapshot',
    description: 'Get detailed information about a specific snapshot including violations, components, and metrics',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Application ID'
        },
        snapshotId: {
          type: 'string',
          description: 'Snapshot ID'
        }
      },
      required: ['domain', 'applicationId', 'snapshotId']
    }
  },

  // ==================== Health Results & Quality Metrics ====================
  {
    name: 'get_health_results',
    description: 'Get assessment results (health metrics) for applications. Returns quality indicators, sizing measures, and business criteria grades.',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Optional: Application ID. If not provided, returns results for all applications'
        },
        snapshotId: {
          type: 'string',
          description: 'Optional: Snapshot ID. If not provided, returns latest snapshot'
        },
        qualityIndicators: {
          type: 'string',
          description: 'Quality indicators to retrieve (e.g., business-criteria, technical-criteria, quality-rules). Use comma-separated values or keywords.'
        },
        sizingMeasures: {
          type: 'string',
          description: 'Sizing measures to retrieve (e.g., technical-size-measures, functional-weight-measures)'
        },
        select: {
          type: 'string',
          description: 'Additional options: violationRatio, evolutionSummary, categories, aggregators'
        }
      },
      required: ['domain']
    }
  },
  {
    name: 'get_quality_indicators',
    description: 'Get quality indicators (business criteria, technical criteria) for an application',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Application ID'
        },
        snapshotId: {
          type: 'string',
          description: 'Snapshot ID'
        },
        metricIds: {
          type: 'string',
          description: 'Comma-separated metric IDs (e.g., 60017 for TQI, 60012 for Changeability)'
        }
      },
      required: ['domain', 'applicationId', 'snapshotId']
    }
  },

  // ==================== Engineering Resources ====================
  {
    name: 'get_violations',
    description: 'Get violations (failed quality rule checks) for an application snapshot with filtering options',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Application ID'
        },
        snapshotId: {
          type: 'string',
          description: 'Snapshot ID'
        },
        rulePattern: {
          type: 'string',
          description: 'Filter by rule pattern ID or name'
        },
        technologies: {
          type: 'string',
          description: 'Filter by technology (e.g., JEE, .NET, SQL)'
        },
        status: {
          type: 'string',
          description: 'Filter by status: added, updated, unchanged'
        },
        startRow: {
          type: 'number',
          description: 'Pagination: first item (default: 1)'
        },
        nbRows: {
          type: 'number',
          description: 'Pagination: max items to return (default: 10)'
        }
      },
      required: ['domain', 'applicationId', 'snapshotId']
    }
  },
  {
    name: 'get_components',
    description: 'Get components (code artifacts) for an application snapshot filtered by health factor',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Application ID'
        },
        snapshotId: {
          type: 'string',
          description: 'Snapshot ID'
        },
        healthFactorId: {
          type: 'string',
          description: 'Health factor ID to filter components (e.g., 60013 for Robustness, 60016 for Security)'
        },
        startRow: {
          type: 'number',
          description: 'Pagination: first item'
        },
        nbRows: {
          type: 'number',
          description: 'Pagination: max items to return'
        }
      },
      required: ['domain', 'applicationId', 'snapshotId', 'healthFactorId']
    }
  },
  {
    name: 'get_transactions',
    description: 'Get transactions (end-to-end execution paths) for an application snapshot',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Application ID'
        },
        snapshotId: {
          type: 'string',
          description: 'Snapshot ID'
        },
        businessCriterionId: {
          type: 'string',
          description: 'Business criterion ID to compute TRI (default: 60017 - TQI)'
        }
      },
      required: ['domain', 'applicationId', 'snapshotId']
    }
  },
  {
    name: 'get_action_plan',
    description: 'Get action plan summary showing remediation actions and prioritized issues',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Application ID'
        },
        snapshotId: {
          type: 'string',
          description: 'Snapshot ID'
        },
        status: {
          type: 'string',
          description: 'Filter by status: added, pending, solved'
        },
        rulePattern: {
          type: 'string',
          description: 'Filter by rule pattern'
        }
      },
      required: ['domain', 'applicationId', 'snapshotId']
    }
  },

  // ==================== Quality Model Configuration ====================
  {
    name: 'get_configuration',
    description: 'Get configuration snapshot including quality model, rules, and thresholds',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        snapshotId: {
          type: 'string',
          description: 'Configuration snapshot ID'
        }
      },
      required: ['domain', 'snapshotId']
    }
  },
  {
    name: 'get_quality_rules',
    description: 'Get quality rules configuration (patterns, thresholds, descriptions)',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        snapshotId: {
          type: 'string',
          description: 'Configuration snapshot ID'
        },
        ruleId: {
          type: 'string',
          description: 'Optional: specific rule ID to retrieve'
        }
      },
      required: ['domain', 'snapshotId']
    }
  },
  {
    name: 'get_rule_pattern',
    description: 'Get detailed rule pattern information including rationale, remediation, and code samples',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        ruleId: {
          type: 'string',
          description: 'Rule pattern ID'
        }
      },
      required: ['domain', 'ruleId']
    }
  },

  // ==================== Quality Standards ====================
  {
    name: 'get_quality_standards',
    description: 'Get quality standard references (CISQ, OWASP, CWE, ISO-5055, etc.) mapped to rules',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        category: {
          type: 'string',
          description: 'Quality standard category (e.g., CISQ, OWASP-2017, CWE)'
        },
        applicationId: {
          type: 'string',
          description: 'Optional: Application ID to filter standards with violations'
        }
      },
      required: ['domain']
    }
  },

  // ==================== Server & User Management ====================
  {
    name: 'get_server_info',
    description: 'Get server status, memory usage, license information, and configuration',
    inputSchema: {
      type: 'object',
      properties: {},
      required: []
    }
  },
  {
    name: 'get_user_info',
    description: 'Get current user information including roles and authorized applications',
    inputSchema: {
      type: 'object',
      properties: {
        applicationName: {
          type: 'string',
          description: 'Application name to check roles for (use $all for all applications)'
        },
        dbType: {
          type: 'string',
          description: 'Database type: AAD or ADG'
        }
      },
      required: []
    }
  },

  // ==================== Search & Reporting ====================
  {
    name: 'search_components',
    description: 'Search for components by name using Lucene index',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Application ID'
        },
        snapshotId: {
          type: 'string',
          description: 'Snapshot ID'
        },
        word: {
          type: 'string',
          description: 'Search term'
        },
        mode: {
          type: 'string',
          description: 'Search mode: prefix or term',
          enum: ['prefix', 'term']
        }
      },
      required: ['domain', 'applicationId', 'snapshotId', 'word']
    }
  },
  {
    name: 'get_findings_report',
    description: 'Generate a detailed findings report with violations, descriptions, and code fragments',
    inputSchema: {
      type: 'object',
      properties: {
        domain: {
          type: 'string',
          description: 'Domain name'
        },
        applicationId: {
          type: 'string',
          description: 'Application ID'
        },
        businessCriteria: {
          type: 'string',
          description: 'Comma-separated business criteria IDs'
        },
        qualityStandards: {
          type: 'string',
          description: 'Quality standard (e.g., ISO-5055, CISQ)'
        },
        select: {
          type: 'string',
          description: 'Include code-fragment for detailed code snippets'
        },
        findingsLimit: {
          type: 'number',
          description: 'Max findings per rule (default: 3)'
        }
      },
      required: ['domain', 'applicationId']
    }
  }
];

// Register tools
server.setRequestHandler(ListToolsRequestSchema, async () => {
  return { tools };
});

// Handle tool execution
server.setRequestHandler(CallToolRequestSchema, async (request) => {
  const { name } = request.params;
  const args: Record<string, any> = (request.params.arguments ?? {}) as Record<string, any>;

  try {
    let endpoint = '';
    let params: Record<string, any> = {};

    switch (name) {
      // ==================== Domain & Application Structure ====================
      case 'list_domains':
        endpoint = '/';
        break;

      case 'get_domain_info':
        endpoint = `/${args.domain}`;
        break;

      case 'list_applications':
        endpoint = `/${args.domain}/applications`;
        break;

      case 'get_application':
        endpoint = `/${args.domain}/applications/${args.applicationId}`;
        break;

      case 'list_snapshots':
        endpoint = `/${args.domain}/applications/${args.applicationId}/snapshots`;
        break;

      case 'get_snapshot':
        endpoint = `/${args.domain}/applications/${args.applicationId}/snapshots/${args.snapshotId}`;
        break;

      // ==================== Health Results ====================
      case 'get_health_results':
        if (args.applicationId && args.snapshotId) {
          endpoint = `/${args.domain}/applications/${args.applicationId}/snapshots/${args.snapshotId}/results`;
        } else if (args.applicationId) {
          endpoint = `/${args.domain}/applications/${args.applicationId}/results`;
        } else {
          endpoint = `/${args.domain}/results`;
        }
        if (args.qualityIndicators) params['quality-indicators'] = args.qualityIndicators;
        if (args.sizingMeasures) params['sizing-measures'] = args.sizingMeasures;
        if (args.select) params['select'] = args.select;
        break;

      case 'get_quality_indicators':
        endpoint = `/${args.domain}/applications/${args.applicationId}/snapshots/${args.snapshotId}/results`;
        if (args.metricIds) {
          params['quality-indicators'] = args.metricIds;
        }
        break;

      // ==================== Engineering Resources ====================
      case 'get_violations':
        endpoint = `/${args.domain}/applications/${args.applicationId}/snapshots/${args.snapshotId}/violations`;
        if (args.rulePattern) params['rule-pattern'] = args.rulePattern;
        if (args.technologies) params['technologies'] = args.technologies;
        if (args.status) params['status'] = args.status;
        if (args.startRow) params['startRow'] = args.startRow;
        if (args.nbRows) params['nbRows'] = args.nbRows;
        break;

      case 'get_components':
        endpoint = `/${args.domain}/applications/${args.applicationId}/snapshots/${args.snapshotId}/components/${args.healthFactorId}`;
        if (args.startRow) params['startRow'] = args.startRow;
        if (args.nbRows) params['nbRows'] = args.nbRows;
        break;

      case 'get_transactions':
        endpoint = `/${args.domain}/applications/${args.applicationId}/snapshots/${args.snapshotId}/transactions`;
        if (args.businessCriterionId) {
          endpoint += `/${args.businessCriterionId}`;
        }
        break;

      case 'get_action_plan':
        endpoint = `/${args.domain}/applications/${args.applicationId}/snapshots/${args.snapshotId}/action-plan/summary`;
        if (args.status) params['status'] = args.status;
        if (args.rulePattern) params['rule-pattern'] = args.rulePattern;
        break;

      // ==================== Configuration ====================
      case 'get_configuration':
        endpoint = `/${args.domain}/configuration/snapshots/${args.snapshotId}`;
        break;

      case 'get_quality_rules':
        if (args.ruleId) {
          endpoint = `/${args.domain}/quality-indicators/${args.ruleId}/snapshots/${args.snapshotId}`;
        } else {
          endpoint = `/${args.domain}/configuration/snapshots/${args.snapshotId}/quality-rules`;
        }
        break;

      case 'get_rule_pattern':
        endpoint = `/${args.domain}/rule-patterns/${args.ruleId}`;
        break;

      // ==================== Quality Standards ====================
      case 'get_quality_standards':
        if (args.category) {
          endpoint = `/${args.domain}/quality-standards-categories/${args.category}`;
        } else if (args.applicationId) {
          endpoint = `/${args.domain}/applications/${args.applicationId}/quality-standards`;
        } else {
          return {
            content: [
              {
                type: 'text',
                text: 'Error: Either category or applicationId must be provided'
              }
            ]
          };
        }
        break;

      // ==================== Server & User ====================
      case 'get_server_info':
        endpoint = '/server';
        break;

      case 'get_user_info':
        endpoint = '/user';
        if (args.applicationName) params['application-name'] = args.applicationName;
        if (args.dbType) params['db-type'] = args.dbType;
        break;

      // ==================== Search & Reporting ====================
      case 'search_components':
        endpoint = `/${args.domain}/applications/${args.applicationId}/snapshots/${args.snapshotId}/search-results`;
        params['items'] = 'components';
        params['word'] = args.word;
        if (args.mode) params['mode'] = args.mode;
        break;

      case 'get_findings_report':
        endpoint = `/${args.domain}/applications/${args.applicationId}/findings-report`;
        if (args.businessCriteria) params['business-criteria'] = args.businessCriteria;
        if (args.qualityStandards) params['quality-standards'] = args.qualityStandards;
        if (args.select) params['select'] = args.select;
        if (args.findingsLimit) params['findings-limit'] = args.findingsLimit;
        break;

      default:
        return {
          content: [
            {
              type: 'text',
              text: `Unknown tool: ${name}`
            }
          ],
          isError: true
        };
    }

    // Make API call
    const response = await apiClient.get(endpoint, { params });

    return {
      content: [
        {
          type: 'text',
          text: JSON.stringify(response.data, null, 2)
        }
      ]
    };

  } catch (error: any) {
    return {
      content: [
        {
          type: 'text',
          text: handleApiError(error)
        }
      ],
      isError: true
    };
  }
});

const readJsonBody = async (req: IncomingMessage): Promise<any | undefined> => {
  return new Promise((resolve, reject) => {
    let body = '';

    req.on('data', (chunk) => {
      body += chunk;
    });

    req.on('end', () => {
      if (!body.trim()) {
        resolve(undefined);
        return;
      }

      try {
        resolve(JSON.parse(body));
      } catch (error) {
        reject(new Error('Invalid JSON body'));
      }
    });

    req.on('error', reject);
  });
};

const writeJson = (res: ServerResponse, statusCode: number, payload: unknown): void => {
  if (res.headersSent) {
    return;
  }

  res.writeHead(statusCode, {
    'Content-Type': 'application/json'
  });
  res.end(JSON.stringify(payload));
};

// Start the server
async function main() {
  const transport = new StreamableHTTPServerTransport({
    sessionIdGenerator: undefined,
    enableJsonResponse: true
  });
  await server.connect(transport);

  const httpServer = createServer(async (req, res) => {
    const pathname = new URL(req.url ?? '/', `http://${req.headers.host ?? 'localhost'}`).pathname;

    if (pathname === '/health') {
      writeJson(res, 200, {
        status: 'ok',
        name: config.server.name,
        version: config.server.version
      });
      return;
    }

    if (pathname !== config.http.path) {
      writeJson(res, 404, {
        error: 'Not Found'
      });
      return;
    }

    try {
      if (req.method === 'POST') {
        const parsedBody = await readJsonBody(req);
        await transport.handleRequest(req, res, parsedBody);
        return;
      }

      if (req.method === 'GET' || req.method === 'DELETE') {
        await transport.handleRequest(req, res);
        return;
      }

      res.setHeader('Allow', 'POST, GET, DELETE');
      writeJson(res, 405, {
        error: 'Method Not Allowed'
      });
    } catch (error) {
      writeLog('ERROR', 'Error while handling HTTP MCP request', error);
      writeJson(res, 500, {
        jsonrpc: '2.0',
        error: {
          code: -32603,
          message: 'Internal server error'
        },
        id: null
      });
    }
  });

  httpServer.listen(config.http.port, config.http.host, () => {
    const startupMessage = `${config.server.name} v${config.server.version} listening on http://${config.http.host}:${config.http.port}${config.http.path}`;
    writeLog('INFO', startupMessage);
  });

  process.on('SIGINT', () => {
    writeLog('INFO', 'SIGINT received, shutting down HTTP server');
    httpServer.close();
    process.exit(0);
  });

  process.on('SIGTERM', () => {
    writeLog('INFO', 'SIGTERM received, shutting down HTTP server');
    httpServer.close();
    process.exit(0);
  });
}

main().catch((error) => {
  writeLog('ERROR', 'Fatal error while starting server', error);
  process.exit(1);
});
