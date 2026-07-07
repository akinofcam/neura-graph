// AI Configuration
export const aiConfig = {
  provider: process.env.AI_PROVIDER || 'openai',
  apiKey: process.env.AI_API_KEY,
  model: process.env.AI_MODEL || 'gpt-4',
  temperature: 0.7,
};

export default aiConfig;
