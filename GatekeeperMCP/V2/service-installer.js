// Windows Service installer for CAST Dashboards MCP Server
import { Service } from 'node-windows';
import * as fs from 'fs';
import * as path from 'path';
import { fileURLToPath } from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);
const logPath = path.join(__dirname, 'log');

fs.mkdirSync(logPath, { recursive: true });

const svc = new Service({
  name: 'CASTDashboardsMCPServer',
  description: 'CAST Dashboards Model Context Protocol Server - exposes CAST REST API to AI agents',
  script: path.join(__dirname, 'build', 'index.js'),
  logpath: logPath,
  nodeOptions: [
    '--harmony',
    '--max_old_space_size=4096'
  ],
  env: [
    {
      name: 'NODE_ENV',
      value: 'production'
    }
  ]
});

// Handle command line arguments
const command = process.argv[2];

if (command === 'install') {
  svc.on('install', () => {
    console.log('Service installed successfully!');
    console.log('Starting service...');
    svc.start();
  });

  svc.on('alreadyinstalled', () => {
    console.log('Service is already installed.');
  });

  console.log('Installing CAST Dashboards MCP Server as Windows service...');
  svc.install();

} else if (command === 'uninstall') {
  svc.on('uninstall', () => {
    console.log('Service uninstalled successfully!');
  });

  svc.on('invalidinstallation', () => {
    console.log('Service is not installed or installation is invalid.');
  });

  console.log('Uninstalling CAST Dashboards MCP Server...');
  svc.uninstall();

} else if (command === 'start') {
  svc.start();
  console.log('Starting CAST Dashboards MCP Server...');

} else if (command === 'stop') {
  svc.stop();
  console.log('Stopping CAST Dashboards MCP Server...');

} else if (command === 'restart') {
  svc.restart();
  console.log('Restarting CAST Dashboards MCP Server...');

} else {
  console.log('CAST Dashboards MCP Server - Windows Service Manager');
  console.log('');
  console.log('Usage:');
  console.log('  npm run install-service   - Install as Windows service');
  console.log('  npm run uninstall-service - Uninstall Windows service');
  console.log('  node service-installer.js start   - Start the service');
  console.log('  node service-installer.js stop    - Stop the service');
  console.log('  node service-installer.js restart - Restart the service');
  console.log('');
  console.log('Note: Run these commands as Administrator');
}
