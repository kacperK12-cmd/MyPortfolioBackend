import { apiRequest } from './client.js'

export const getBlogposts = signal => apiRequest('/blogposts', { signal })
export const getBlogpost = (id, signal) => apiRequest(`/blogposts/${id}`, { signal })
export const createBlogpost = blogpost => apiRequest('/blogposts', { method: 'POST', body: blogpost })
export const updateBlogpost = (id, blogpost) => apiRequest(`/blogposts/${id}`, { method: 'PUT', body: blogpost })
export const deleteBlogpost = id => apiRequest(`/blogposts/${id}`, { method: 'DELETE' })
